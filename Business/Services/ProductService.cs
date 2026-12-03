using AutoMapper;
using Business.Dtos.ProductDtos;
using Business.Interfaces;
using DataAccess.Interfaces;
using Entity.Common.Models;

namespace Business.Services;

public class ProductService : IProductService
{
    private readonly IGenericRepository<Product> _productRepository;
    private readonly IMapper _mapper;

    public ProductService(IGenericRepository<Product> productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }
    public async Task<List<ProductResponseDto>> GetAllProductsAsync()
    {
        var products = _productRepository.GetAllAsync();
        if (products == null)
        {
            throw new Exception("No products found.");
        }
        return _mapper.Map<List<ProductResponseDto>>(products);
    }

    public async Task<ProductResponseDto> CreateProductAsync(CreateProductDto createProductDto)
    {
        if (createProductDto == null)
        {
            throw new ArgumentNullException(nameof(createProductDto));
        }
        if (createProductDto.Price < 0)
        {
            throw new ArgumentException("Price cannot be negative.");
        }
        if (createProductDto.Stock < 0)
        {
            throw new ArgumentException("Stock cannot be negative.");
        }
        if (string.IsNullOrWhiteSpace(createProductDto.Name))
        {
            throw new ArgumentException("Name cannot be empty.");
        }
        var existingProducts = _productRepository.FindAsync(p => p.Name == createProductDto.Name).Result;
        if (existingProducts.Any())
        {
            throw new ArgumentException("A product with the same name already exists.");
        }
        var product = _mapper.Map<Product>(createProductDto);
        await _productRepository.AddAsync(product);
        await _productRepository.SaveChangesAsync();
        return _mapper.Map<ProductResponseDto>(product);
    }

    public async Task<ProductResponseDto> UpdateProductAsync(int id, UpdateProductDto updateProductDto)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid product ID.");
        }
        var existingProduct = await _productRepository.GetByIdAsync(id);
        if (existingProduct == null)
        {
            throw new KeyNotFoundException($"Product with ID {id} not found.");
        }
        if (string.IsNullOrWhiteSpace(updateProductDto.Name))
        {
            throw new ArgumentException("Name cannot be empty.");
        }
        if (updateProductDto.Price < 0)
        {
            throw new ArgumentException("Price cannot be negative.");
        }
        if (updateProductDto.Stock < 0)
        {
            throw new ArgumentException("Stock cannot be negative.");
        }
        _mapper.Map(updateProductDto, existingProduct);
        await _productRepository.UpdateAsync(existingProduct);
        await _productRepository.SaveChangesAsync();

        return _mapper.Map<ProductResponseDto>(existingProduct);
    }

    public async Task DeleteProductAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid product ID.");
        }
        var existingProduct = await _productRepository.GetByIdAsync(id);
        if (existingProduct == null)
        {
            throw new KeyNotFoundException($"Product with ID {id} not found.");
        }
        await _productRepository.DeleteAsync(existingProduct);
        await _productRepository.SaveChangesAsync();
    }

    public async Task<List<ProductResponseDto>> GetProductsByCategoryIdAsync(int categoryId)
    {
        if (categoryId <= 0)
        {
            throw new ArgumentException("Invalid category ID.");
        }
        var products = await _productRepository.FindAsync(p => p.CategoryId == categoryId);
        if (products == null || !products.Any())
        {
            throw new KeyNotFoundException($"No products found for category ID {categoryId}.");
        }
        return _mapper.Map<List<ProductResponseDto>>(products);
    }

    public async Task<List<ProductResponseDto>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice)
    {
        if (minPrice < 0 || maxPrice < 0)
        {
            throw new ArgumentException("Price cannot be negative.");
        }
        if (minPrice > maxPrice)
        {
            throw new ArgumentException("Minimum price cannot be greater than maximum price.");
        }
        var products = await _productRepository.FindAsync(p => p.Price >= minPrice && p.Price <= maxPrice);
        if (products == null || !products.Any())
        {
            throw new KeyNotFoundException($"No products found in the price range {minPrice} - {maxPrice}.");
        }
        return _mapper.Map<List<ProductResponseDto>>(products);
    }

    public async Task<List<ProductResponseDto>> GetProductsByAvailabilityAsync(bool isAvailable)
    {
        if (isAvailable)
        {
            var products = await _productRepository.FindAsync(p => p.Stock > 0);
            if (products == null || !products.Any())
            {
                throw new KeyNotFoundException("No available products found.");
            }
            return _mapper.Map<List<ProductResponseDto>>(products);
        }
        else
        {
            var products = await _productRepository.FindAsync(p => p.Stock <= 0);
            if (products == null || !products.Any())
            {
                throw new KeyNotFoundException("No unavailable products found.");
            }
            return _mapper.Map<List<ProductResponseDto>>(products);
        }
    }

    public async Task<List<ProductResponseDto>> GetProductsBySearchTermAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            throw new ArgumentException("Search term cannot be empty.");
        }
        if (searchTerm.Length < 3)
        {
            throw new ArgumentException("Search term must be at least 3 characters long.");
        }
        var products = await _productRepository.FindAsync(p => p.Name.Contains(searchTerm) || p.Description.Contains(searchTerm));
        if (products == null || !products.Any())
        {
            throw new KeyNotFoundException($"No products found matching the search term '{searchTerm}'.");
        }
        return _mapper.Map<List<ProductResponseDto>>(products);
    }

    public async Task<List<ProductResponseDto>> GetProductsBySortOrderAsync(string sortBy, bool ascending)
    {
        if (string.IsNullOrWhiteSpace(sortBy))
        {
            throw new ArgumentException("Sort by parameter cannot be empty.");
        }
        if (sortBy != "Name" && sortBy != "Price")
        {
            throw new ArgumentException("Sort by parameter must be 'Name', 'Price'");
        }
        var products = ascending
            ? await _productRepository.SortingAsync(p => sortBy == "Name" ? p.Name : sortBy == "Price" ? p.Price : false)
            : await _productRepository.SortingAsync(p => sortBy == "Name" ? p.Name : sortBy == "Price" ? p.Price :  false);
        return _mapper.Map<List<ProductResponseDto>>(products);
    }

    public async Task<ProductResponseDto> GetProductByIdAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid product ID.");
        }
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
        {
            throw new KeyNotFoundException($"Product with ID {id} not found.");
        }
        return _mapper.Map<ProductResponseDto>(product);
    }
}
