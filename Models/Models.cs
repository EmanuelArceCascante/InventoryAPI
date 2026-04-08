namespace InventoryAPI.Models;

public class User
{
    public int    UserId       { get; set; }
    public string Username     { get; set; } = string.Empty;
    public string Email        { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public int    RoleId       { get; set; }
    public string RoleName     { get; set; } = string.Empty;
    public bool   IsActive     { get; set; }
    public DateTime CreatedAt  { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class Role
{
    public int    RoleId      { get; set; }
    public string Name        { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class Category
{
    public int    CategoryId  { get; set; }
    public string Name        { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool   IsActive    { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class Supplier
{
    public int    SupplierId { get; set; }
    public string Name       { get; set; } = string.Empty;
    public string Contact    { get; set; } = string.Empty;
    public string Email      { get; set; } = string.Empty;
    public string Phone      { get; set; } = string.Empty;
    public string Address    { get; set; } = string.Empty;
    public bool   IsActive   { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class Product
{
    public int     ProductId    { get; set; }
    public string  SKU          { get; set; } = string.Empty;
    public string  Name         { get; set; } = string.Empty;
    public string? Description  { get; set; }
    public int     CategoryId   { get; set; }
    public string  CategoryName { get; set; } = string.Empty;
    public int?    SupplierId   { get; set; }
    public string? SupplierName { get; set; }
    public decimal Price        { get; set; }
    public decimal CostPrice    { get; set; }
    public int     StockMin     { get; set; }
    public int     StockMax     { get; set; }
    public int     CurrentStock { get; set; }
    public bool    IsActive     { get; set; }
    public DateTime  CreatedAt  { get; set; }
    public DateTime? UpdatedAt  { get; set; }
}

public class Inventory
{
    public int      InventoryId  { get; set; }
    public int      ProductId    { get; set; }
    public int      Quantity     { get; set; }
    public DateTime UpdatedAt    { get; set; }
}

public class MovementType
{
    public int    MovementTypeId { get; set; }
    public string Name           { get; set; } = string.Empty;
    public char   Direction      { get; set; }   // 'I' | 'D' | 'N'
}

public class StockMovement
{
    public int      MovementId       { get; set; }
    public int      ProductId        { get; set; }
    public string   ProductName      { get; set; } = string.Empty;
    public string   SKU              { get; set; } = string.Empty;
    public int      MovementTypeId   { get; set; }
    public string   MovementTypeName { get; set; } = string.Empty;
    public char     Direction        { get; set; }
    public int      Quantity         { get; set; }
    public int      QuantityBefore   { get; set; }
    public int      QuantityAfter    { get; set; }
    public string?  Notes            { get; set; }
    public int      UserId           { get; set; }
    public string   Username         { get; set; } = string.Empty;
    public DateTime CreatedAt        { get; set; }
}

public class StockSummary
{
    public int     ProductId    { get; set; }
    public string  SKU          { get; set; } = string.Empty;
    public string  Name         { get; set; } = string.Empty;
    public string  CategoryName { get; set; } = string.Empty;
    public int     CurrentStock { get; set; }
    public int     StockMin     { get; set; }
    public int     StockMax     { get; set; }
    public bool    IsLowStock   { get; set; }
}

public class DashboardSummary
{
    public int     TotalProducts       { get; set; }
    public int     TotalCategories     { get; set; }
    public int     TotalSuppliers      { get; set; }
    public int     LowStockCount       { get; set; }
    public decimal TotalInventoryValue { get; set; }
    public int     MovementsToday      { get; set; }
}
