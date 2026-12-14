using Application.DTOs;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class CategoryService(ICategoryRepository categoryRepository) : ICategoryService
{
    private readonly ICategoryRepository repository = categoryRepository;
    public async Task AddCategory(AddCategory category)
    {
        var cate = new Category
        {
            Name = category.Name,
        };
        await repository.AddCategory(cate);
    }

    public async Task DelateCategory(int id)
    {
        await repository.DelateCategory(id);
    }

    public async Task<List<CategoryDto>> GetCategories()
    {
        var categories = await repository.GetCategories();
        var res = categories.Select(x=>new CategoryDto()
        {
            Id = x.Id,
            Name = x.Name
        }).ToList();
        return res;
    }

    public async Task<CategoryDto> GetCategpry(int id)
    {
        var ca = await repository.GetCategpry(id);
        var cate = new CategoryDto
        {
            Id = ca.Id,
            Name = ca.Name
        };
        return cate;
    }

    public async Task UpdateCategory(CategoryDto category)
    {
    var cate = new Category
    {
        Id = category.Id,
        Name = category.Name
    };

    await repository.UpdateCategory(cate);
    }

}
