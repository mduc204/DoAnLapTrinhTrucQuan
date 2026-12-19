using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using Microsoft.Data.SqlClient;
using DoAnLapTrinhTrucQuan.Data;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models.Catalog;
using DoAnLapTrinhTrucQuan.Models.Inventory;

namespace DoAnLapTrinhTrucQuan.DAL
{
    public class ProductDAL
    {
        private static int ParseDbCategoryId(string? categoryId, string? categoryName = null)
        {
            if (!string.IsNullOrWhiteSpace(categoryId))
            {
                string digits = categoryId.Trim().ToUpperInvariant().Replace("DM", "");
                if (int.TryParse(digits, out int id) && id > 0)
                {
                    return id;
                }
            }

            if (!string.IsNullOrWhiteSpace(categoryName))
            {
                object? res = DbHelper.ExecuteScalar(
                    "SELECT CategoryId FROM Categories WHERE Name = @Name",
                    new[] { new SqlParameter("@Name", categoryName) });
                if (res != null && res != DBNull.Value)
                {
                    return Convert.ToInt32(res);
                }
            }

            return 1;
        }

        private static Color GetCategoryColor(string categoryCode) => categoryCode switch
        {
            "DM01" => ColorTranslator.FromHtml("#6F4E37"),
            "DM02" => ColorTranslator.FromHtml("#382213"),
            "DM03" => ColorTranslator.FromHtml("#E76F51"),
            "DM04" => ColorTranslator.FromHtml("#C8963E"),
            "DM05" => ColorTranslator.FromHtml("#2A9D8F"),
            _ => ColorTranslator.FromHtml("#E09F3E")
        };

        private static Image LoadOrCreateImage(string code, string name, string catCode, string? imageUrl)
        {
            if (!string.IsNullOrWhiteSpace(imageUrl) && File.Exists(imageUrl))
            {
                try
                {
                    using var fs = new FileStream(imageUrl, FileMode.Open, FileAccess.Read);
                    return new Bitmap(Image.FromStream(fs));
                }
                catch { }
            }
            return MockDataService.Instance.TaoHinhMinhHoa(code, name, GetCategoryColor(catCode), Color.White);
        }

        private static Product MapProduct(DataRow r)
        {
            string code = r["Code"]?.ToString() ?? string.Empty;
            string name = r["Name"]?.ToString() ?? string.Empty;
            int dbCatId = Convert.ToInt32(r["CategoryId"]);
            string catCode = $"DM{dbCatId:D2}";
            string imageUrl = r["ImageUrl"] == DBNull.Value ? string.Empty : r["ImageUrl"]?.ToString() ?? string.Empty;
            bool isActive = Convert.ToBoolean(r["IsActive"]);

            return new Product
            {
                ProductId = code,
                ProductName = name,
                CategoryId = catCode,
                CategoryName = r["CategoryName"]?.ToString() ?? string.Empty,
                Price = Convert.ToDecimal(r["Price"]),
                CostPrice = r["CostPrice"] == DBNull.Value ? 0 : Convert.ToDecimal(r["CostPrice"]),
                Description = r["Description"] == DBNull.Value ? string.Empty : r["Description"]?.ToString() ?? string.Empty,
                ImagePath = imageUrl,
                Status = isActive ? "Đang bán" : "Tạm ngưng",
                HasRecipe = Convert.ToBoolean(r["HasRecipe"]),
                Image = LoadOrCreateImage(code, name, catCode, imageUrl)
            };
        }

        public List<Product> GetAll()
        {
            const string sql = @"
                SELECT m.MenuItemId, m.Code, m.Name, m.CategoryId, c.Name AS CategoryName,
                       m.Price, m.ImageUrl, m.Description, m.IsActive,
                       ISNULL((SELECT SUM(ROUND(r.Quantity * i.ImportPrice, 0))
                               FROM Recipes r
                               JOIN Ingredients i ON r.IngredientId = i.IngredientId
                               WHERE r.MenuItemId = m.MenuItemId), 0) AS CostPrice,
                       CASE WHEN EXISTS (SELECT 1 FROM Recipes r WHERE r.MenuItemId = m.MenuItemId) THEN 1 ELSE 0 END AS HasRecipe
                FROM MenuItems m
                JOIN Categories c ON m.CategoryId = c.CategoryId
                ORDER BY m.CategoryId, m.Code";

            DataTable dt = DbHelper.ExecuteQuery(sql);
            var list = new List<Product>(dt.Rows.Count);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapProduct(row));
            }
            return list;
        }

        public Product? GetById(string productId)
        {
            const string sql = @"
                SELECT m.MenuItemId, m.Code, m.Name, m.CategoryId, c.Name AS CategoryName,
                       m.Price, m.ImageUrl, m.Description, m.IsActive,
                       ISNULL((SELECT SUM(ROUND(r.Quantity * i.ImportPrice, 0))
                               FROM Recipes r
                               JOIN Ingredients i ON r.IngredientId = i.IngredientId
                               WHERE r.MenuItemId = m.MenuItemId), 0) AS CostPrice,
                       CASE WHEN EXISTS (SELECT 1 FROM Recipes r WHERE r.MenuItemId = m.MenuItemId) THEN 1 ELSE 0 END AS HasRecipe
                FROM MenuItems m
                JOIN Categories c ON m.CategoryId = c.CategoryId
                WHERE m.Code = @Code";

            DataTable dt = DbHelper.ExecuteQuery(sql, new[] { new SqlParameter("@Code", productId) });
            return dt.Rows.Count > 0 ? MapProduct(dt.Rows[0]) : null;
        }

        public bool Insert(Product product)
        {
            if (GetById(product.ProductId) != null) return false;

            int dbCatId = ParseDbCategoryId(product.CategoryId, product.CategoryName);
            bool isActive = !string.Equals(product.Status, "Tạm ngưng", StringComparison.OrdinalIgnoreCase);

            const string sql = @"
                INSERT INTO MenuItems (Code, Name, CategoryId, Price, ImageUrl, Description, IsActive)
                VALUES (@Code, @Name, @CategoryId, @Price, @ImageUrl, @Description, @IsActive)";

            int rows = DbHelper.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@Code", product.ProductId),
                new SqlParameter("@Name", product.ProductName),
                new SqlParameter("@CategoryId", dbCatId),
                new SqlParameter("@Price", product.Price),
                new SqlParameter("@ImageUrl", string.IsNullOrWhiteSpace(product.ImagePath) ? DBNull.Value : product.ImagePath),
                new SqlParameter("@Description", string.IsNullOrWhiteSpace(product.Description) ? DBNull.Value : product.Description),
                new SqlParameter("@IsActive", isActive)
            });
            return rows > 0;
        }

        public bool Update(Product product)
        {
            int dbCatId = ParseDbCategoryId(product.CategoryId, product.CategoryName);
            bool isActive = !string.Equals(product.Status, "Tạm ngưng", StringComparison.OrdinalIgnoreCase);

            const string sql = @"
                UPDATE MenuItems
                SET Name = @Name,
                    CategoryId = @CategoryId,
                    Price = @Price,
                    ImageUrl = @ImageUrl,
                    Description = @Description,
                    IsActive = @IsActive
                WHERE Code = @Code";

            int rows = DbHelper.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@Code", product.ProductId),
                new SqlParameter("@Name", product.ProductName),
                new SqlParameter("@CategoryId", dbCatId),
                new SqlParameter("@Price", product.Price),
                new SqlParameter("@ImageUrl", string.IsNullOrWhiteSpace(product.ImagePath) ? DBNull.Value : product.ImagePath),
                new SqlParameter("@Description", string.IsNullOrWhiteSpace(product.Description) ? DBNull.Value : product.Description),
                new SqlParameter("@IsActive", isActive)
            });
            return rows > 0;
        }

        public bool Delete(string productId)
        {
            using SqlConnection conn = DbHelper.GetConnection();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();
            try
            {
                using var cmdId = new SqlCommand("SELECT MenuItemId FROM MenuItems WHERE Code = @Code", conn, tx);
                cmdId.Parameters.AddWithValue("@Code", productId);
                object? idObj = cmdId.ExecuteScalar();
                if (idObj == null || idObj == DBNull.Value) return false;
                int menuItemId = Convert.ToInt32(idObj);

                using (var cmdDelBom = new SqlCommand("DELETE FROM Recipes WHERE MenuItemId = @Id", conn, tx))
                {
                    cmdDelBom.Parameters.AddWithValue("@Id", menuItemId);
                    cmdDelBom.ExecuteNonQuery();
                }

                using (var cmdDel = new SqlCommand("DELETE FROM MenuItems WHERE MenuItemId = @Id", conn, tx))
                {
                    cmdDel.Parameters.AddWithValue("@Id", menuItemId);
                    cmdDel.ExecuteNonQuery();
                }

                tx.Commit();
                return true;
            }
            catch
            {
                tx.Rollback();
                return false;
            }
        }

        public List<RecipeBOM> GetBOM(string productId)
        {
            const string sql = @"
                SELECT m.Code AS ProductCode, i.Code AS IngredientCode, i.Name AS IngredientName,
                       i.WarehouseLocation, r.Quantity, i.Unit, i.ImportPrice
                FROM Recipes r
                JOIN MenuItems m ON r.MenuItemId = m.MenuItemId
                JOIN Ingredients i ON r.IngredientId = i.IngredientId
                WHERE m.Code = @Code
                ORDER BY i.Code";

            DataTable dt = DbHelper.ExecuteQuery(sql, new[] { new SqlParameter("@Code", productId) });
            var list = new List<RecipeBOM>(dt.Rows.Count);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new RecipeBOM
                {
                    ProductId = row["ProductCode"]?.ToString() ?? productId,
                    IngredientId = row["IngredientCode"]?.ToString() ?? string.Empty,
                    IngredientName = row["IngredientName"]?.ToString() ?? string.Empty,
                    WarehouseLocation = row["WarehouseLocation"]?.ToString() ?? string.Empty,
                    Quantity = Convert.ToDecimal(row["Quantity"]),
                    Unit = row["Unit"]?.ToString() ?? string.Empty,
                    UnitPrice = Convert.ToDecimal(row["ImportPrice"])
                });
            }
            return list;
        }

        public bool SaveBOM(string productId, List<RecipeBOM> bomList)
        {
            using SqlConnection conn = DbHelper.GetConnection();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();
            try
            {
                using var cmdId = new SqlCommand("SELECT MenuItemId FROM MenuItems WHERE Code = @Code", conn, tx);
                cmdId.Parameters.AddWithValue("@Code", productId);
                object? idObj = cmdId.ExecuteScalar();
                if (idObj == null || idObj == DBNull.Value) return false;
                int menuItemId = Convert.ToInt32(idObj);

                using (var cmdDel = new SqlCommand("DELETE FROM Recipes WHERE MenuItemId = @MenuItemId", conn, tx))
                {
                    cmdDel.Parameters.AddWithValue("@MenuItemId", menuItemId);
                    cmdDel.ExecuteNonQuery();
                }

                foreach (var bom in bomList)
                {
                    if (bom.Quantity <= 0) continue;
                    using var cmdIng = new SqlCommand("SELECT IngredientId FROM Ingredients WHERE Code = @IngCode", conn, tx);
                    cmdIng.Parameters.AddWithValue("@IngCode", bom.IngredientId);
                    object? ingObj = cmdIng.ExecuteScalar();
                    if (ingObj == null || ingObj == DBNull.Value) continue;

                    using var cmdIns = new SqlCommand(
                        "INSERT INTO Recipes (MenuItemId, IngredientId, Quantity) VALUES (@MenuItemId, @IngredientId, @Quantity)",
                        conn, tx);
                    cmdIns.Parameters.AddWithValue("@MenuItemId", menuItemId);
                    cmdIns.Parameters.AddWithValue("@IngredientId", Convert.ToInt32(ingObj));
                    cmdIns.Parameters.AddWithValue("@Quantity", bom.Quantity);
                    cmdIns.ExecuteNonQuery();
                }

                tx.Commit();
                return true;
            }
            catch
            {
                tx.Rollback();
                return false;
            }
        }

        public List<Category> GetCategories()
        {
            const string sql = @"
                SELECT c.CategoryId, c.Name,
                       COUNT(m.MenuItemId) AS ProductCount
                FROM Categories c
                LEFT JOIN MenuItems m ON m.CategoryId = c.CategoryId
                WHERE c.IsActive = 1
                GROUP BY c.CategoryId, c.Name
                ORDER BY c.CategoryId";

            DataTable dt = DbHelper.ExecuteQuery(sql);
            var list = new List<Category>(dt.Rows.Count);
            foreach (DataRow row in dt.Rows)
            {
                int dbId = Convert.ToInt32(row["CategoryId"]);
                list.Add(new Category
                {
                    CategoryId = $"DM{dbId:D2}",
                    CategoryName = row["Name"]?.ToString() ?? string.Empty,
                    ProductCount = Convert.ToInt32(row["ProductCount"])
                });
            }
            return list;
        }

        public List<Ingredient> GetIngredients()
        {
            return new InventoryDAL().GetAll();
        }
    }
}
