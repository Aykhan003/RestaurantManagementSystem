using Business.Dtos.ProductDtos;

namespace Business.Interfaces;

public interface IProductService
{
    public Task<List<ProductResponseDto>> GetAllProductsAsync();
    public Task<ProductResponseDto> GetProductByIdAsync(int id);
    public Task<ProductResponseDto> CreateProductAsync(CreateProductDto createProductDto);
    public Task<ProductResponseDto> UpdateProductAsync(int id, UpdateProductDto updateProductDto);
    public Task DeleteProductAsync(int id);
    public Task<List<ProductResponseDto>> GetProductsByCategoryIdAsync(int categoryId);
    public Task<List<ProductResponseDto>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice);
    public Task<List<ProductResponseDto>> GetProductsByAvailabilityAsync(bool isAvailable);
    public Task<List<ProductResponseDto>> GetProductsBySearchTermAsync(string searchTerm);
    public Task<List<ProductResponseDto>> GetProductsBySortOrderAsync(string sortBy, bool ascending);
}
