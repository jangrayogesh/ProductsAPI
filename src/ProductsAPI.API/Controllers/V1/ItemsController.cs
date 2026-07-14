using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductsAPI.Application.DTOs;
using ProductsAPI.Application.DTOs.Common;
using ProductsAPI.Application.Interfaces;

namespace ProductsAPI.API.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/products/{productId:int}/items")]
[Authorize]
public class ItemsController : ControllerBase
{
    private readonly IItemService _service;

    public ItemsController(IItemService service) => _service = service;

    /// <summary>Get all items for a product</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByProduct(int productId, CancellationToken ct = default)
    {
        var items = await _service.GetByProductIdAsync(productId, ct);
        return Ok(ApiResponse<IEnumerable<ItemDto>>.Ok(items));
    }

    /// <summary>Get item by ID</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int productId, int id, CancellationToken ct = default)
    {
        var item = await _service.GetByIdAsync(id, ct);
        return Ok(ApiResponse<ItemDto>.Ok(item));
    }

    /// <summary>Create a new item for a product</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ItemDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(int productId, [FromBody] CreateItemDto dto, CancellationToken ct = default)
    {
        var createDto = dto with { ProductId = productId };
        var item = await _service.CreateAsync(createDto, ct);
        return CreatedAtAction(nameof(GetById), new { productId, id = item.Id }, ApiResponse<ItemDto>.Ok(item, "Item created successfully."));
    }

    /// <summary>Update an item</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(int productId, int id, [FromBody] UpdateItemDto dto, CancellationToken ct = default)
    {
        var item = await _service.UpdateAsync(id, dto, ct);
        return Ok(ApiResponse<ItemDto>.Ok(item, "Item updated successfully."));
    }

    /// <summary>Delete an item</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int productId, int id, CancellationToken ct = default)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }
}
