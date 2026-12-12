using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(ICategoryRepository categoryRepository): ControllerBase
{
    private readonly ICategoryRepository repository = categoryRepository;

    [HttpGet]
    public async Task<List<Category>> GetCategories()
    {
        var categories = await repository.GetCategories();
        return categories;
    }

    [HttpGet("{id:int}")]
    public async Task<Category> GetCategoryAsync(int id)
    {
        var category = await repository.GetCategpry(id);
        return category;
    }

    [HttpPost]
    public async Task<IActionResult> AddCategoryAsync(Category category)
    {
        await repository.AddCategory(category);
        return Ok("Added new category.");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCategoryAsync(int id)
    {
        await repository.DelateCategory(id);
        return Ok();
    }

    [HttpPut]
    public async Task<IActionResult> UpdateCategoryAsync(Category category)
    {
        await repository.UpdateCategory(category);
        return Ok();
    }
}
