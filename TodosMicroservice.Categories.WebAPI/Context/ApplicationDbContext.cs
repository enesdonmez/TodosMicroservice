using Microsoft.EntityFrameworkCore;
using TodosMicroservice.Categories.WebAPI.Models;

namespace TodosMicroservice.Categories.WebAPI.Context;

public sealed class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }
}
