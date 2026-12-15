using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DoAnLapTrinhTrucQuan.Helpers;
using DoAnLapTrinhTrucQuan.Models.Inventory;

namespace DoAnLapTrinhTrucQuan.DAL
{
    public class InventoryDAL
    {
        private static Ingredient MapIngredient(DataRow r)
        {
            return new Ingredient
            {
                IngredientId = r["Code"]?.ToString() ?? string.Empty,
                IngredientName = r["Name"]?.ToString() ?? string.Empty,
                GroupName = r["GroupName"]?.ToString() ?? "Cà phê",
                Unit = r["Unit"]?.ToString() ?? "gram (g)",
                ImportPrice = Convert.ToDecimal(r["ImportPrice"]),
                StockQuantity = Convert.ToDecimal(r["StockQuantity"]),
                MinStock = Convert.ToDecimal(r["MinStock"]),
                WarehouseLocation = r["WarehouseLocation"]?.ToString() ?? "Kho mát quầy Bar",
                IsActive = Convert.ToBoolean(r["IsActive"])
            };
        }

        private static int ResolveEmployeeId(SqlConnection conn, SqlTransaction tx, string performedBy)
        {
            if (!string.IsNullOrWhiteSpace(performedBy))
            {
                using var cmd = new SqlCommand("SELECT TOP 1 EmployeeId FROM Employee WHERE FullName = @Name OR Username = @Name", conn, tx);
                cmd.Parameters.AddWithValue("@Name", performedBy.Trim());
                object? res = cmd.ExecuteScalar();
                if (res != null && res != DBNull.Value) return Convert.ToInt32(res);
            }

            using var cmdDefault = new SqlCommand("SELECT TOP 1 EmployeeId FROM Employee ORDER BY EmployeeId", conn, tx);
            object? fallback = cmdDefault.ExecuteScalar();
            return fallback != null && fallback != DBNull.Value ? Convert.ToInt32(fallback) : 1;
        }

        private static string NextTxCode(SqlConnection conn, SqlTransaction tx, string prefix)
        {
            string baseCode = $"{prefix}{DateTime.Now:yyMMddHHmmss}";
            string code = baseCode;
            int suffix = 0;
            while (true)
            {
                using var cmd = new SqlCommand("SELECT COUNT(1) FROM StockTransaction WHERE Code = @Code", conn, tx);
                cmd.Parameters.AddWithValue("@Code", code);
                if (Convert.ToInt32(cmd.ExecuteScalar()) == 0) return code;
                suffix++;
                code = $"{prefix}{DateTime.Now:yyMMddHHmm}{suffix:D2}";
            }
        }

        public List<Ingredient> GetAll()
        {
            const string sql = @"
                SELECT Code, Name, GroupName, Unit, ImportPrice, StockQuantity, MinStock, WarehouseLocation, IsActive
                FROM Ingredient
                ORDER BY IngredientId";

            DataTable dt = DbHelper.ExecuteQuery(sql);
            var list = new List<Ingredient>(dt.Rows.Count);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapIngredient(row));
            }
            return list;
        }

        public Ingredient? GetById(string id)
        {
            const string sql = @"
                SELECT Code, Name, GroupName, Unit, ImportPrice, StockQuantity, MinStock, WarehouseLocation, IsActive
                FROM Ingredient
                WHERE Code = @Code";

            DataTable dt = DbHelper.ExecuteQuery(sql, new[] { new SqlParameter("@Code", id) });
            return dt.Rows.Count > 0 ? MapIngredient(dt.Rows[0]) : null;
        }

        public bool Insert(Ingredient ingredient, string performedBy = "Nguyễn Văn Hưng")
        {
            if (GetById(ingredient.IngredientId) != null) return false;

            using SqlConnection conn = DbHelper.GetConnection();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();
            try
            {
                const string sqlIns = @"
                    INSERT INTO Ingredient (Code, Name, GroupName, Unit, ImportPrice, StockQuantity, MinStock, WarehouseLocation, IsActive)
                    VALUES (@Code, @Name, @GroupName, @Unit, @ImportPrice, @StockQuantity, @MinStock, @WarehouseLocation, @IsActive);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                int ingId;
                using (var cmd = new SqlCommand(sqlIns, conn, tx))
                {
                    cmd.Parameters.AddWithValue("@Code", ingredient.IngredientId);
                    cmd.Parameters.AddWithValue("@Name", ingredient.IngredientName);
                    cmd.Parameters.AddWithValue("@GroupName", string.IsNullOrWhiteSpace(ingredient.GroupName) ? "Cà phê" : ingredient.GroupName);
                    cmd.Parameters.AddWithValue("@Unit", ingredient.Unit);
                    cmd.Parameters.AddWithValue("@ImportPrice", ingredient.ImportPrice);
                    cmd.Parameters.AddWithValue("@StockQuantity", ingredient.StockQuantity);
                    cmd.Parameters.AddWithValue("@MinStock", ingredient.MinStock);
                    cmd.Parameters.AddWithValue("@WarehouseLocation", string.IsNullOrWhiteSpace(ingredient.WarehouseLocation) ? "Kho mát quầy Bar" : ingredient.WarehouseLocation);
                    cmd.Parameters.AddWithValue("@IsActive", ingredient.IsActive);
                    ingId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                if (ingredient.StockQuantity > 0)
                {
                    int empId = ResolveEmployeeId(conn, tx, performedBy);
                    string txCode = NextTxCode(conn, tx, "PN");
                    int txId;
                    using (var cmdTx = new SqlCommand(
                        "INSERT INTO StockTransaction (Code, Type, SupplierId, EmployeeId, Note) VALUES (@Code, 'Import', NULL, @EmpId, @Note); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                        conn, tx))
                    {
                        cmdTx.Parameters.AddWithValue("@Code", txCode);
                        cmdTx.Parameters.AddWithValue("@EmpId", empId);
                        cmdTx.Parameters.AddWithValue("@Note", "Khởi tạo tồn kho ban đầu");
                        txId = Convert.ToInt32(cmdTx.ExecuteScalar());
                    }

                    using var cmdDet = new SqlCommand(
                        "INSERT INTO StockTransactionDetail (StockTransactionId, IngredientId, Quantity, UnitCost) VALUES (@TxId, @IngId, @Qty, @Cost)",
                        conn, tx);
                    cmdDet.Parameters.AddWithValue("@TxId", txId);
                    cmdDet.Parameters.AddWithValue("@IngId", ingId);
                    cmdDet.Parameters.AddWithValue("@Qty", ingredient.StockQuantity);
                    cmdDet.Parameters.AddWithValue("@Cost", Math.Round(ingredient.ImportPrice, 0));
                    cmdDet.ExecuteNonQuery();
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

        public bool Update(Ingredient ingredient)
        {
            const string sql = @"
                UPDATE Ingredient
                SET Name = @Name,
                    GroupName = @GroupName,
                    Unit = @Unit,
                    ImportPrice = @ImportPrice,
                    MinStock = @MinStock,
                    WarehouseLocation = @WarehouseLocation,
                    IsActive = @IsActive
                WHERE Code = @Code";

            int rows = DbHelper.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@Code", ingredient.IngredientId),
                new SqlParameter("@Name", ingredient.IngredientName),
                new SqlParameter("@GroupName", string.IsNullOrWhiteSpace(ingredient.GroupName) ? "Cà phê" : ingredient.GroupName),
                new SqlParameter("@Unit", ingredient.Unit),
                new SqlParameter("@ImportPrice", ingredient.ImportPrice),
                new SqlParameter("@MinStock", ingredient.MinStock),
                new SqlParameter("@WarehouseLocation", string.IsNullOrWhiteSpace(ingredient.WarehouseLocation) ? "Kho mát quầy Bar" : ingredient.WarehouseLocation),
                new SqlParameter("@IsActive", ingredient.IsActive)
            });
            return rows > 0;
        }

        public void SyncStockFromExcel(Ingredient item, string performedBy)
        {
            using SqlConnection conn = DbHelper.GetConnection();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();
            try
            {
                int ingId;
                decimal oldStock;
                using (var cmdGet = new SqlCommand("SELECT IngredientId, StockQuantity FROM Ingredient WHERE Code = @Code", conn, tx))
                {
                    cmdGet.Parameters.AddWithValue("@Code", item.IngredientId);
                    using var reader = cmdGet.ExecuteReader();
                    if (!reader.Read()) return;
                    ingId = reader.GetInt32(0);
                    oldStock = reader.GetDecimal(1);
                }

                decimal diff = item.StockQuantity - oldStock;
                using (var cmdUpd = new SqlCommand(@"
                    UPDATE Ingredient
                    SET StockQuantity = @Stock,
                        ImportPrice = CASE WHEN @Price > 0 THEN @Price ELSE ImportPrice END,
                        GroupName = CASE WHEN @GroupName <> '' THEN @GroupName ELSE GroupName END,
                        Unit = CASE WHEN @Unit <> '' THEN @Unit ELSE Unit END
                    WHERE IngredientId = @Id", conn, tx))
                {
                    cmdUpd.Parameters.AddWithValue("@Id", ingId);
                    cmdUpd.Parameters.AddWithValue("@Stock", item.StockQuantity);
                    cmdUpd.Parameters.AddWithValue("@Price", item.ImportPrice);
                    cmdUpd.Parameters.AddWithValue("@GroupName", item.GroupName ?? string.Empty);
                    cmdUpd.Parameters.AddWithValue("@Unit", item.Unit ?? string.Empty);
                    cmdUpd.ExecuteNonQuery();
                }

                int empId = ResolveEmployeeId(conn, tx, performedBy);
                string txCode = NextTxCode(conn, tx, "DC");
                int txId;
                using (var cmdTx = new SqlCommand(
                    "INSERT INTO StockTransaction (Code, Type, SupplierId, EmployeeId, Note) VALUES (@Code, 'Adjust', NULL, @EmpId, @Note); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    conn, tx))
                {
                    cmdTx.Parameters.AddWithValue("@Code", txCode);
                    cmdTx.Parameters.AddWithValue("@EmpId", empId);
                    cmdTx.Parameters.AddWithValue("@Note", "Đồng bộ cập nhật từ tệp Excel");
                    txId = Convert.ToInt32(cmdTx.ExecuteScalar());
                }

                using (var cmdDet = new SqlCommand(
                    "INSERT INTO StockTransactionDetail (StockTransactionId, IngredientId, Quantity, UnitCost) VALUES (@TxId, @IngId, @Qty, @Cost)",
                    conn, tx))
                {
                    cmdDet.Parameters.AddWithValue("@TxId", txId);
                    cmdDet.Parameters.AddWithValue("@IngId", ingId);
                    cmdDet.Parameters.AddWithValue("@Qty", diff);
                    cmdDet.Parameters.AddWithValue("@Cost", Math.Round(item.ImportPrice, 0));
                    cmdDet.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public List<InventoryTransaction> GetHistory(string ingredientId)
        {
            const string sql = @"
                SELECT st.Code AS TransactionId, i.Code AS IngredientId, st.CreatedAt,
                       st.Type, d.Quantity, st.Note,
                       ISNULL(e.FullName, N'Quản lý ca') AS PerformedBy,
                       i.StockQuantity AS CurrentStock
                FROM StockTransactionDetail d
                JOIN StockTransaction st ON d.StockTransactionId = st.StockTransactionId
                JOIN Ingredient i ON d.IngredientId = i.IngredientId
                LEFT JOIN Employee e ON st.EmployeeId = e.EmployeeId
                WHERE i.Code = @Code
                ORDER BY st.CreatedAt DESC, d.DetailId DESC";

            DataTable dt = DbHelper.ExecuteQuery(sql, new[] { new SqlParameter("@Code", ingredientId) });
            var list = new List<InventoryTransaction>(dt.Rows.Count);
            if (dt.Rows.Count == 0) return list;

            decimal runningBalance = Convert.ToDecimal(dt.Rows[0]["CurrentStock"]);

            foreach (DataRow row in dt.Rows)
            {
                string type = row["Type"]?.ToString() ?? "Import";
                decimal rawQty = Convert.ToDecimal(row["Quantity"]);
                decimal signedQty = type == "Export" ? -Math.Abs(rawQty) : rawQty;
                string note = row["Note"] == DBNull.Value ? string.Empty : row["Note"]?.ToString() ?? string.Empty;
                DateTime time = Convert.ToDateTime(row["CreatedAt"]);

                string displayType = type switch
                {
                    "Import" => "Nhập kho",
                    "Export" => string.IsNullOrWhiteSpace(note) ? "Xuất kho" : note,
                    "Adjust" => "Điều chỉnh",
                    _ => type
                };

                list.Add(new InventoryTransaction
                {
                    TransactionId = row["TransactionId"]?.ToString() ?? string.Empty,
                    IngredientId = row["IngredientId"]?.ToString() ?? ingredientId,
                    TransactionTime = time,
                    DisplayTime = time.Date == DateTime.Today ? $"{time:HH:mm} hôm nay" : time.ToString("dd/MM HH:mm"),
                    TransactionType = displayType,
                    Quantity = signedQty,
                    BalanceAfter = runningBalance,
                    PerformedBy = row["PerformedBy"]?.ToString() ?? "Nguyễn Văn Hưng",
                    Note = note
                });

                runningBalance -= signedQty;
                if (runningBalance < 0) runningBalance = 0;
            }

            return list;
        }

        public void ImportStock(string id, decimal quantity, decimal price, string note, string performedBy)
        {
            using SqlConnection conn = DbHelper.GetConnection();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();
            try
            {
                int ingId;
                using (var cmdUpd = new SqlCommand(@"
                    UPDATE Ingredient
                    SET StockQuantity = StockQuantity + @Qty,
                        ImportPrice = CASE WHEN @Price > 0 THEN @Price ELSE ImportPrice END
                    OUTPUT INSERTED.IngredientId
                    WHERE Code = @Code", conn, tx))
                {
                    cmdUpd.Parameters.AddWithValue("@Code", id);
                    cmdUpd.Parameters.AddWithValue("@Qty", quantity);
                    cmdUpd.Parameters.AddWithValue("@Price", price);
                    object? res = cmdUpd.ExecuteScalar();
                    if (res == null || res == DBNull.Value) throw new InvalidOperationException("Không tìm thấy nguyên liệu.");
                    ingId = Convert.ToInt32(res);
                }

                int empId = ResolveEmployeeId(conn, tx, performedBy);
                string txCode = NextTxCode(conn, tx, "PN");
                int txId;
                using (var cmdTx = new SqlCommand(
                    "INSERT INTO StockTransaction (Code, Type, SupplierId, EmployeeId, Note) VALUES (@Code, 'Import', NULL, @EmpId, @Note); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    conn, tx))
                {
                    cmdTx.Parameters.AddWithValue("@Code", txCode);
                    cmdTx.Parameters.AddWithValue("@EmpId", empId);
                    cmdTx.Parameters.AddWithValue("@Note", string.IsNullOrWhiteSpace(note) ? "Nhập kho" : note);
                    txId = Convert.ToInt32(cmdTx.ExecuteScalar());
                }

                using (var cmdDet = new SqlCommand(
                    "INSERT INTO StockTransactionDetail (StockTransactionId, IngredientId, Quantity, UnitCost) VALUES (@TxId, @IngId, @Qty, @Cost)",
                    conn, tx))
                {
                    cmdDet.Parameters.AddWithValue("@TxId", txId);
                    cmdDet.Parameters.AddWithValue("@IngId", ingId);
                    cmdDet.Parameters.AddWithValue("@Qty", quantity);
                    cmdDet.Parameters.AddWithValue("@Cost", Math.Round(price, 0));
                    cmdDet.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public void ExportStock(string id, decimal quantity, string reason, string performedBy, string note = "")
        {
            using SqlConnection conn = DbHelper.GetConnection();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();
            try
            {
                int ingId;
                using (var cmdUpd = new SqlCommand(@"
                    UPDATE Ingredient
                    SET StockQuantity = CASE WHEN StockQuantity - @Qty < 0 THEN 0 ELSE StockQuantity - @Qty END
                    OUTPUT INSERTED.IngredientId
                    WHERE Code = @Code", conn, tx))
                {
                    cmdUpd.Parameters.AddWithValue("@Code", id);
                    cmdUpd.Parameters.AddWithValue("@Qty", quantity);
                    object? res = cmdUpd.ExecuteScalar();
                    if (res == null || res == DBNull.Value) throw new InvalidOperationException("Không tìm thấy nguyên liệu.");
                    ingId = Convert.ToInt32(res);
                }

                int empId = ResolveEmployeeId(conn, tx, performedBy);
                string txCode = NextTxCode(conn, tx, "PX");
                string fullNote = string.IsNullOrWhiteSpace(reason) ? note : (string.IsNullOrWhiteSpace(note) ? reason : $"{reason} - {note}");

                int txId;
                using (var cmdTx = new SqlCommand(
                    "INSERT INTO StockTransaction (Code, Type, SupplierId, EmployeeId, Note) VALUES (@Code, 'Export', NULL, @EmpId, @Note); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    conn, tx))
                {
                    cmdTx.Parameters.AddWithValue("@Code", txCode);
                    cmdTx.Parameters.AddWithValue("@EmpId", empId);
                    cmdTx.Parameters.AddWithValue("@Note", string.IsNullOrWhiteSpace(fullNote) ? "Xuất kho" : fullNote);
                    txId = Convert.ToInt32(cmdTx.ExecuteScalar());
                }

                using (var cmdDet = new SqlCommand(
                    "INSERT INTO StockTransactionDetail (StockTransactionId, IngredientId, Quantity, UnitCost) VALUES (@TxId, @IngId, @Qty, NULL)",
                    conn, tx))
                {
                    cmdDet.Parameters.AddWithValue("@TxId", txId);
                    cmdDet.Parameters.AddWithValue("@IngId", ingId);
                    cmdDet.Parameters.AddWithValue("@Qty", quantity);
                    cmdDet.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public bool ToggleActive(string id)
        {
            const string sql = @"
                UPDATE Ingredient
                SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END
                WHERE Code = @Code";
            return DbHelper.ExecuteNonQuery(sql, new[] { new SqlParameter("@Code", id) }) > 0;
        }
    }

    public class NguyenLieuDAL : InventoryDAL
    {
    }
}
