using InventoryAPI.DTOs;
using InventoryAPI.Models;
using InventoryAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
//[Authorize]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _service;

    public CategoriesController(ICategoryService service) => _service = service;

    /// <summary>Obtiene todas las categorías activas.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<Category>>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _service.GetAllAsync();
        return Ok(ApiResponse<IEnumerable<Category>>.Ok(categories));
    }

    /// <summary>Obtiene una categoría por ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<Category>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _service.GetByIdAsync(id);
        return Ok(ApiResponse<Category>.Ok(category));
    }

    /// <summary>Crea una nueva categoría.</summary>
    [HttpPost]
    [Authorize(Policy = "ManagerUp")]
    [ProducesResponseType(typeof(ApiResponse<int>), 201)]
    public async Task<IActionResult> Create([FromBody] CreateCategoryRequest request)
    {
        var id = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id },
            ApiResponse<int>.Ok(id, "Categoría creada correctamente."));
    }

    /// <summary>Actualiza una categoría existente.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = "ManagerUp")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryRequest request)
    {
        await _service.UpdateAsync(id, request);
        return NoContent();
    }

    /// <summary>Elimina (soft delete) una categoría.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
