using System.Data;
using Dapper;
using InventoryAPI.Data;
using InventoryAPI.DTOs;
using InventoryAPI.Models;
using InventoryAPI.Repositories.Interfaces;

namespace InventoryAPI.Repositories;

public class InventoryRepository : IInventoryRepository
{
    private readonly SqlConnectionFactory _factory;

    public InventoryRepository(SqlConnectionFactory factory) => _factory = factory;

    public async Task<IEnumerable<StockSummary>> GetCurrentStockAsync(bool onlyLowStock = false)
    {
        using var conn = _factory.Create();
        return await conn.QueryAsync<StockSummary>(
            "sp_GetCurrentStock",
            new { OnlyLowStock = onlyLowStock ? 1 : 0 },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<(int NewStock, int PrevStock)> RegisterMovementAsync(
        StockMovementRequest request, int userId)
    {
        using var conn = _factory.Create();
        var result = await conn.QuerySingleAsync<dynamic>(
            "sp_RegisterStockMovement",
            new
            {
                request.ProductId,
                request.MovementTypeId,
                request.Quantity,
                request.Notes,
                UserId = userId
            },
            commandType: CommandType.StoredProcedure);

        return ((int)result.NewStock, (int)result.PreviousStock);
    }

    public async Task<IEnumerable<StockMovement>> GetMovementsAsync(StockMovementFilter filter)
    {
        using var conn = _factory.Create();
        return await conn.QueryAsync<StockMovement>(
            "sp_GetStockMovements",
            new
            {
                filter.ProductId,
                UserId   = (int?)null,
                DateFrom = filter.DateFrom.HasValue ? filter.DateFrom.Value.Date : (DateTime?)null,
                DateTo   = filter.DateTo.HasValue   ? filter.DateTo.Value.Date   : (DateTime?)null,
                filter.PageNumber,
                filter.PageSize
            },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<DashboardSummary> GetDashboardSummaryAsync()
    {
        using var conn = _factory.Create();
        return await conn.QuerySingleAsync<DashboardSummary>(
            "sp_GetDashboardSummary",
            commandType: CommandType.StoredProcedure);
    }
}
