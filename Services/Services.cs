using InventoryAPI.DTOs;
using InventoryAPI.Models;
using InventoryAPI.Repositories.Interfaces;
using InventoryAPI.Services.Interfaces;

namespace InventoryAPI.Services;

// ── AuthService ───────────────────────────────────────────────────────────────

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IJwtService     _jwt;

    public AuthService(IUserRepository users, IJwtService jwt)
    {
        _users = users;
        _jwt   = jwt;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await _users.GetByUsernameAsync(request.Username)
            ?? throw new UnauthorizedAccessException("Credenciales incorrectas.");

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Credenciales incorrectas.");

        return new LoginResponse(
            Token:     _jwt.GenerateToken(user),
            Username:  user.Username,
            Email:     user.Email,
            Role:      user.RoleName,
            ExpiresAt: _jwt.GetExpiration());
    }

    public async Task<int> RegisterAsync(RegisterRequest request)
    {
        var hash = BCrypt.Net.BCrypt.HashPassword(request.Password, workFactor: 11);
        return await _users.CreateAsync(request.Username, request.Email, hash, request.RoleId);
    }
}

// ── CategoryService ───────────────────────────────────────────────────────────

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repo;

    public CategoryService(ICategoryRepository repo) => _repo = repo;

    public Task<IEnumerable<Category>> GetAllAsync() => _repo.GetAllAsync();

    public async Task<Category> GetByIdAsync(int id)
    {
        var cat = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Categoría {id} no encontrada.");
        return cat;
    }

    public Task<int> CreateAsync(CreateCategoryRequest request) =>
        _repo.CreateAsync(request.Name, request.Description);

    public async Task UpdateAsync(int id, UpdateCategoryRequest request)
    {
        await GetByIdAsync(id); // valida existencia
        await _repo.UpdateAsync(id, request.Name, request.Description);
    }

    public async Task DeleteAsync(int id)
    {
        await GetByIdAsync(id);
        await _repo.DeleteAsync(id);
    }
}

// ── ProductService ────────────────────────────────────────────────────────────

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;

    public ProductService(IProductRepository repo) => _repo = repo;

    public async Task<PagedResult<Product>> GetPagedAsync(ProductFilterRequest filter)
    {
        var (items, total) = await _repo.GetPagedAsync(filter);
        return new PagedResult<Product>
        {
            Data        = items,
            TotalRecords = total,
            PageNumber  = filter.PageNumber,
            PageSize    = filter.PageSize
        };
    }

    public async Task<Product> GetByIdAsync(int id)
    {
        return await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Producto {id} no encontrado.");
    }

    public Task<int> CreateAsync(CreateProductRequest request, int userId) =>
        _repo.CreateAsync(request, userId);

    public async Task UpdateAsync(int id, UpdateProductRequest request)
    {
        await GetByIdAsync(id);
        await _repo.UpdateAsync(id, request);
    }

    public async Task DeleteAsync(int id)
    {
        await GetByIdAsync(id);
        await _repo.DeleteAsync(id);
    }
}

// ── InventoryService ──────────────────────────────────────────────────────────

public class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _repo;

    public InventoryService(IInventoryRepository repo) => _repo = repo;

    public Task<IEnumerable<StockSummary>> GetCurrentStockAsync(bool onlyLowStock) =>
        _repo.GetCurrentStockAsync(onlyLowStock);

    public Task<(int NewStock, int PrevStock)> RegisterMovementAsync(
        StockMovementRequest request, int userId) =>
        _repo.RegisterMovementAsync(request, userId);

    public Task<IEnumerable<StockMovement>> GetMovementsAsync(StockMovementFilter filter) =>
        _repo.GetMovementsAsync(filter);

    public Task<DashboardSummary> GetDashboardSummaryAsync() =>
        _repo.GetDashboardSummaryAsync();
}
