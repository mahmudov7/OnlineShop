using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController(IProductRepository productRepository) : ControllerBase
{
     private readonly IProductRepository repository = productRepository;

    [HttpGet]
    public async Task<List<Product>> GetProducts()
    {
        var products = await repository.GetProducts();
        return products;
    }

    [HttpGet("{id:int}")]
    public async Task<Product> GetProduct(int id)
    {
        var product = await repository.GetProduct(id);
        return product;
    }

    [HttpPost]
    public async Task<IActionResult> AddCategoryAsync(Product product)
    {
        await repository.AddProduct(product);
        return Ok("Added new category.");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delateproduct(int id)
    {
        await repository.DelateProduct(id);
        return Ok();
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProduct(Product product)
    {
        await repository.UpdateProduct(product);
        return Ok();
    }
}
