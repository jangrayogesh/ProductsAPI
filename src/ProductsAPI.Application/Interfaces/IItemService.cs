using ProductsAPI.Application.DTOs;

namespace ProductsAPI.Application.Interfaces;

public interface IItemService
{
    Task<IEnumerable<ItemDto>> GetByProductIdAsync(int productId, CancellationToken ct = default);
    Task<ItemDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ItemDto> CreateAsync(CreateItemDto dto, CancellationToken ct = default);
    Task<ItemDto> UpdateAsync(int id, UpdateItemDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
