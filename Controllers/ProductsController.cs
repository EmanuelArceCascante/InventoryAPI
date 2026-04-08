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
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service) => _service = service;

    /// <summary>Obtiene productos paginados con filtros opcionales.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<Product>>), 200)]
    public async Task<IActionResult> GetAll([FromQuery] ProductFilterRequest filter)
    {
        var result = await _service.GetPagedAsync(filter);
        return Ok(ApiResponse<PagedResult<Product>>.Ok(result));
    }

    /// <summary>Obtiene un producto por ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<Product>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _service.GetByIdAsync(id);
        return Ok(ApiResponse<Product>.Ok(product));
    }

    /// <summary>Crea un producto nuevo con stock inicial opcional.</summary>
    [HttpPost]
    [Authorize(Policy = "ManagerUp")]
    [ProducesResponseType(typeof(ApiResponse<int>), 201)]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
    {
        var userId = ClaimsHelper.GetUserId(User);
        var id     = await _service.CreateAsync(request, userId);
        return CreatedAtAction(nameof(GetById), new { id },
            ApiResponse<int>.Ok(id, "Producto creado correctamente."));
    }

    /// <summary>Actualiza los datos de un producto.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = "ManagerUp")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductRequest request)
    {
        await _service.UpdateAsync(id, request);
        return NoContent();
    }

    /// <summary>Elimina (soft delete) un producto.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
