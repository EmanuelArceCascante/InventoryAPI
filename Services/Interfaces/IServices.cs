using InventoryAPI.DTOs;
using InventoryAPI.Models;

namespace InventoryAPI.Services.Interfaces;

public interface IJwtService
{
    string   GenerateToken(User user);
    DateTime GetExpiration();
}

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task<int>           RegisterAsync(RegisterRequest request);
}

public interface ICategoryService
{
    Task<IEnumerable<Category>> GetAllAsync();
    Task<Category>              GetByIdAsync(int id);
    Task<int>                   CreateAsync(CreateCategoryRequest request);
    Task                        UpdateAsync(int id, UpdateCategoryRequest request);
    Task                        DeleteAsync(int id);
}

public interface IProductService
{
    Task<PagedResult<Product>> GetPagedAsync(ProductFilterRequest filter);
    Task<Product>              GetByIdAsync(int id);
    Task<int>                  CreateAsync(CreateProductRequest request, int userId);
    Task                       UpdateAsync(int id, UpdateProductRequest request);
    Task                       DeleteAsync(int id);
}

public interface IInventoryService
{
    Task<IEnumerable<StockSummary>>    GetCurrentStockAsync(bool onlyLowStock);
    Task<(int NewStock, int PrevStock)> RegisterMovementAsync(StockMovementRequest request, int userId);
    Task<IEnumerable<StockMovement>>   GetMovementsAsync(StockMovementFilter filter);
    Task<DashboardSummary>             GetDashboardSummaryAsync();
}
