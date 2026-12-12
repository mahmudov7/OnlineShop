using Dapper;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class ProductRepository(ApplicationDbContext applicationDbContext) : IProductRepository
{
    private readonly ApplicationDbContext _context = applicationDbContext;
    public async Task AddProduct(Product product)
    {
        using var conn = _context.Connection();
        conn.Open();
        var s = "Insert into Products (Name,Price,CategoryId) values (@name,@price,@categoryId)";
        await conn.ExecuteAsync(s,product);
    }

    public async Task DelateProduct(int id)
    {
        using var conn = _context.Connection();
        conn.Open();
        var s = "delete from products where Id = @id";
        await conn.ExecuteAsync(s,new {id});
    }

    public async Task<Product> GetProduct(int id)
    {
        using var conn = _context.Connection();
        conn.Open();
        var s = "select * from products where Id = @id";
        return await conn.QueryFirstOrDefaultAsync<Product>(s,new {id});
    }

    public async Task<List<Product>> GetProducts()
    {
        using var conn = _context.Connection();
        conn.Open();
        var s = "select * from products";
        var a = await conn.QueryAsync<Product>(s);
        return a.ToList();
    }

    public async Task UpdateProduct(Product product)
    {
        using var con = _context.Connection();
        con.Open();
        var s = "update products set Name = @name , Price = @price,CategoryId = @categoryId where Id=@id";
        await con.ExecuteAsync(s,product);
    }
}
