using System.Data;
using Dapper;
using InventoryAPI.Data;
using InventoryAPI.DTOs;
using InventoryAPI.Models;
using InventoryAPI.Repositories.Interfaces;

namespace InventoryAPI.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly SqlConnectionFactory _factory;

    public ProductRepository(SqlConnectionFactory factory) => _factory = factory;

    public async Task<(IEnumerable<Product> Items, int Total)> GetPagedAsync(ProductFilterRequest filter)
    {
        using var conn = _factory.Create();

        
        using var multi = await conn.QueryMultipleAsync(
            "sp_GetProducts",
            new
            {
                filter.CategoryId,
                filter.SearchTerm,
                OnlyActive = filter.OnlyActive ? 1 : 0,
                filter.PageNumber,
                filter.PageSize
            },
            commandType: CommandType.StoredProcedure);

        var total = await multi.ReadSingleAsync<int>();
        var items = await multi.ReadAsync<Product>();
        return (items, total);
    }

    public async Task<Product?> GetByIdAsync(int productId)
    {
        using var conn = _factory.Create();
        return await conn.QuerySingleOrDefaultAsync<Product>(
            "sp_GetProductById",
            new { ProductId = productId },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> CreateAsync(CreateProductRequest req, int userId)
    {
        using var conn = _factory.Create();
        return await conn.ExecuteScalarAsync<int>(
            "sp_CreateProduct",
            new
            {
                req.SKU,
                req.Name,
                req.Description,
                req.CategoryId,
                req.SupplierId,
                req.Price,
                req.CostPrice,
                req.StockMin,
                req.StockMax,
                InitialQty = req.InitialQty,
                UserId     = userId
            },
            commandType: CommandType.StoredProcedure);
    }

    public async Task UpdateAsync(int productId, UpdateProductRequest req)
    {
        using var conn = _factory.Create();
        await conn.ExecuteAsync(
            "sp_UpdateProduct",
            new
            {
                ProductId = productId,
                req.SKU,
                req.Name,
                req.Description,
                req.CategoryId,
                req.SupplierId,
                req.Price,
                req.CostPrice,
                req.StockMin,
                req.StockMax
            },
            commandType: CommandType.StoredProcedure);
    }

    public async Task DeleteAsync(int productId)
    {
        using var conn = _factory.Create();
        await conn.ExecuteAsync(
            "sp_DeleteProduct",
            new { ProductId = productId },
            commandType: CommandType.StoredProcedure);
    }
}
