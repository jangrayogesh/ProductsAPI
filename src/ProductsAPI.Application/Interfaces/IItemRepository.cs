using ProductsAPI.Domain.Entities;

namespace ProductsAPI.Application.Interfaces;

public interface IItemRepository
{
    Task<IEnumerable<Item>> GetByProductIdAsync(int productId, CancellationToken ct = default);
    Task<Item?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Item> AddAsync(Item item, CancellationToken ct = default);
    Task UpdateAsync(Item item, CancellationToken ct = default);
    Task DeleteAsync(Item item, CancellationToken ct = default);
    Task<bool> ExistsAsync(int id, CancellationToken ct = default);
}
