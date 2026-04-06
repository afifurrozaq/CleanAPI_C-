using Microsoft.EntityFrameworkCore;
using CleanApi.Domain.Entities;

namespace CleanApi.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<Product> Products { get; set; }
}