using Application.DTOs;
using Domain.Interfaces;
using Domain.Models;
namespace Application.Services;

public class ProductService(IProductRepository productRepository) : IProductService
{
    private readonly IProductRepository repository = productRepository;
    public async Task AddProduct(AddProduct product)
    {
        var prod = new Product
        {
            Name = product.Name,
            Price = product.Price,
            CategoryId = product.CategoryId
        };
        await repository.AddProduct(prod);
    }

    public async Task DelateProduct(int id)
    {
        await repository.DelateProduct(id);
    }

    public async Task<ProductDto> GetProduct(int id)
    {
        var product = await repository.GetProduct(id);
        var productdto = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            CategoryId = product.CategoryId
        };
        return productdto;
    }

    public async Task<List<ProductDto>> GetProducts()
    {
        var products = await repository.GetProducts();
        var result = products.Select(x=>new ProductDto()
        {
            Id = x.Id,
            Name = x.Name,
            Price = x.Price,
            CategoryId = x.CategoryId
        }).ToList();
        return result;
    }

    public async Task UpdateProduct(ProductDto product)
    {
        var prod = new Product
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            CategoryId = product.CategoryId
        };
        await repository.UpdateProduct(prod);
    }

}
