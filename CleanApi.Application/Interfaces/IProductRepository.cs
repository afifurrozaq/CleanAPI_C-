using CleanApi.Domain.Entities;

namespace CleanApi.Application.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task AddAsync(Product product);
}