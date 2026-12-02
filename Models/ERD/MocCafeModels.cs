using System;
using System.Collections.Generic;

namespace DoAnLapTrinhTrucQuan.Models.ERD
{
    public class Role
    {
        public int RoleId { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class Employee
    {
        public int EmployeeId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public int RoleId { get; set; }
        public bool IsActive { get; set; }
    }

    public class PasswordResetOtp
    {
        public int OtpId { get; set; }
        public int EmployeeId { get; set; }
        public string OtpCode { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; }
    }

    public class Shift
    {
        public int ShiftId { get; set; }
        public string Name { get; set; } = string.Empty;
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }

    public class ShiftAssignment
    {
        public int EmployeeId { get; set; }
        public int ShiftId { get; set; }
        public DateTime WorkDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class Supplier
    {
        public int SupplierId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Phone { get; set; }
    }

    public class Ingredient
    {
        public int IngredientId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal StockQuantity { get; set; }
        public decimal MinStock { get; set; }
    }

    public class StockTransaction
    {
        public int StockTransactionId { get; set; }
        public int? SupplierId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Type { get; set; } = string.Empty;

        public ICollection<StockTransactionDetail> Details { get; set; }
            = new List<StockTransactionDetail>();
    }

    public class StockTransactionDetail
    {
        public int DetailId { get; set; }
        public int StockTransactionId { get; set; }
        public int IngredientId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
    }

    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<MenuItem> MenuItems { get; set; }
            = new List<MenuItem>();
    }

    public class MenuItem
    {
        public int MenuItemId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Recipe> Recipes { get; set; }
            = new List<Recipe>();
    }

    public class Recipe
    {
        public int MenuItemId { get; set; }
        public int IngredientId { get; set; }
        public decimal Quantity { get; set; }
    }

    public class Area
    {
        public int AreaId { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<DiningTable> DiningTables { get; set; }
            = new List<DiningTable>();
    }

    public class DiningTable
    {
        public int TableId { get; set; }
        public string Code { get; set; } = string.Empty;
        public int AreaId { get; set; }
        public int Capacity { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class Voucher
    {
        public int VoucherId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string DiscountType { get; set; } = string.Empty;
        public decimal DiscountValue { get; set; }
        public decimal MinOrderAmount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int UsageLimit { get; set; }
        public bool IsActive { get; set; }
    }

    public class Order
    {
        public int OrderId { get; set; }
        public string Code { get; set; } = string.Empty;
        public int TableId { get; set; }
        public int EmployeeId { get; set; }
        public int? VoucherId { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }

        public ICollection<OrderDetail> OrderDetails { get; set; }
            = new List<OrderDetail>();
    }

    public class OrderDetail
    {
        public int OrderDetailId { get; set; }
        public int OrderId { get; set; }
        public int MenuItemId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string? Note { get; set; }
    }

    public class Payment
    {
        public int PaymentId { get; set; }
        public int OrderId { get; set; }
        public string Method { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal DiscountAmount { get; set; }
        public DateTime PaidAt { get; set; }
    }

    public class Invoice
    {
        public int InvoiceId { get; set; }
        public string Code { get; set; } = string.Empty;
        public int OrderId { get; set; }
        public DateTime IssuedAt { get; set; }
    }
}
