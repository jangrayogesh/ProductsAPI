using ProductsAPI.Application.DTOs;
using ProductsAPI.Application.DTOs.Common;

namespace ProductsAPI.Application.Interfaces;

public interface IProductService
{
    Task<PagedResultDto<ProductDto>> GetAllAsync(int pageNumber, int pageSize, CancellationToken ct = default);
    Task<ProductDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ProductDto> CreateAsync(CreateProductDto dto, string createdBy, CancellationToken ct = default);
    Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto, string modifiedBy, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
