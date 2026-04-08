using System.Data;
using Dapper;
using InventoryAPI.Data;
using InventoryAPI.Models;
using InventoryAPI.Repositories.Interfaces;

namespace InventoryAPI.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly SqlConnectionFactory _factory;

    public CategoryRepository(SqlConnectionFactory factory) => _factory = factory;

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        using var conn = _factory.Create();
        return await conn.QueryAsync<Category>(
            "sp_GetAllCategories",
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Category?> GetByIdAsync(int categoryId)
    {
        using var conn = _factory.Create();
        return await conn.QuerySingleOrDefaultAsync<Category>(
            "sp_GetCategoryById",
            new { CategoryId = categoryId },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> CreateAsync(string name, string? description)
    {
        using var conn = _factory.Create();
        return await conn.ExecuteScalarAsync<int>(
            "sp_CreateCategory",
            new { Name = name, Description = description },
            commandType: CommandType.StoredProcedure);
    }

    public async Task UpdateAsync(int categoryId, string name, string? description)
    {
        using var conn = _factory.Create();
        await conn.ExecuteAsync(
            "sp_UpdateCategory",
            new { CategoryId = categoryId, Name = name, Description = description },
            commandType: CommandType.StoredProcedure);
    }

    public async Task DeleteAsync(int categoryId)
    {
        using var conn = _factory.Create();
        await conn.ExecuteAsync(
            "sp_DeleteCategory",
            new { CategoryId = categoryId },
            commandType: CommandType.StoredProcedure);
    }
}
