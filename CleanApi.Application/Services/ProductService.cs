using CleanApi.Application.Interfaces;
using CleanApi.Domain.Entities;

namespace CleanApi.Application.Services;

public class ProductService
{
    private readonly IProductRepository _repo;

    public ProductService(IProductRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<Product>> GetAll()
    {
        return await _repo.GetAllAsync();
    }

    public async Task<Product> Create(string name)
    {
        var product = new Product(name);
        await _repo.AddAsync(product);
        return product;
    }
}