using InventoryAPI.DTOs;
using InventoryAPI.Helpers;
using InventoryAPI.Models;
using InventoryAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _service;

    public InventoryController(IInventoryService service) => _service = service;

    /// <summary>Retorna el stock actual de todos los productos.</summary>
    [HttpGet("stock")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<StockSummary>>), 200)]
    public async Task<IActionResult> GetStock([FromQuery] bool onlyLowStock = false)
    {
        var stock = await _service.GetCurrentStockAsync(onlyLowStock);
        return Ok(ApiResponse<IEnumerable<StockSummary>>.Ok(stock));
    }

    /// <summary>Registra un movimiento de entrada, salida o ajuste.</summary>
    [HttpPost("movements")]
    [Authorize(Policy = "ManagerUp")]
    [ProducesResponseType(typeof(ApiResponse<object>), 200)]
    public async Task<IActionResult> RegisterMovement([FromBody] StockMovementRequest request)
    {
        var userId = ClaimsHelper.GetUserId(User);
        var (newStock, prevStock) = await _service.RegisterMovementAsync(request, userId);
        return Ok(ApiResponse<object>.Ok(new { newStock, prevStock },
            "Movimiento registrado correctamente."));
    }

    /// <summary>Retorna el historial de movimientos con filtros.</summary>
    [HttpGet("movements")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<StockMovement>>), 200)]
    public async Task<IActionResult> GetMovements([FromQuery] StockMovementFilter filter)
    {
        var movements = await _service.GetMovementsAsync(filter);
        return Ok(ApiResponse<IEnumerable<StockMovement>>.Ok(movements));
    }

    /// <summary>Retorna el resumen del dashboard.</summary>
    [HttpGet("dashboard")]
    [ProducesResponseType(typeof(ApiResponse<DashboardSummary>), 200)]
    public async Task<IActionResult> GetDashboard()
    {
        var summary = await _service.GetDashboardSummaryAsync();
        return Ok(ApiResponse<DashboardSummary>.Ok(summary));
    }
}
