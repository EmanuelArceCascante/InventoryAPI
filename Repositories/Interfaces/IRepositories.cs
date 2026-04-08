using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Repositories.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByIdAsync(int userId);
    Task<int>   CreateAsync(string username, string email, string passwordHash, int roleId);
}

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync();
    Task<Category?>             GetByIdAsync(int categoryId);
    Task<int>                   CreateAsync(string name, string? description);
    Task                        UpdateAsync(int categoryId, string name, string? description);
    Task                        DeleteAsync(int categoryId);
}

public interface IProductRepository
{
    Task<(IEnumerable<Product> Items, int Total)> GetPagedAsync(ProductFilterRequest filter);
    Task<Product?> GetByIdAsync(int productId);
    Task<int>      CreateAsync(CreateProductRequest request, int userId);
    Task           UpdateAsync(int productId, UpdateProductRequest request);
    Task           DeleteAsync(int productId);
}

public interface IInventoryRepository
{
    Task<IEnumerable<StockSummary>>    GetCurrentStockAsync(bool onlyLowStock = false);
    Task<(int NewStock, int PrevStock)> RegisterMovementAsync(StockMovementRequest request, int userId);
    Task<IEnumerable<StockMovement>>   GetMovementsAsync(StockMovementFilter filter);
    Task<DashboardSummary>             GetDashboardSummaryAsync();
}
