using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public class CategoryRepository(ApplicationDbContext applicationDbContext) : ICategoryRepository
{
    private readonly ApplicationDbContext _context = applicationDbContext;
    public async Task AddCategory(Category category)
    {
        using var con = _context.Connection();
        con.Open();
        var sql="insert into categories (name) values(@name)";
        await con.ExecuteAsync(sql,new {category.Name});
    }

    public async Task DelateCategory(int id)
    {
        using var con=_context.Connection();
        con.Open();
        var sql = "Delete from categories where id = @id";
        await con.ExecuteAsync(sql,new {id});
        
    }

    public async Task<List<Category>> GetCategories()
    {
        using var con= _context.Connection();
        con.Open();
        var sql="select * from categories";
        var categories=await con.QueryAsync<Category>(sql);
        return categories.ToList();
    }

    public async Task<Category> GetCategpry(int id)
    {
        using var con = _context.Connection();
        con.Open();
        var sql = "select * from categories where id = @id";
        var category = await con.QueryFirstOrDefaultAsync(sql,new {id});
        return category;
    }

    public async Task UpdateCategory(Category category)
    {
        using var conn=_context.Connection();
        conn.Open();
        var sql = "update categories set name = @name where id=@id";
        await conn.ExecuteAsync(sql,category);
    }
}
