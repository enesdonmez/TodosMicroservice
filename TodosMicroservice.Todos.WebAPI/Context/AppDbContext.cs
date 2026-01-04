using Microsoft.EntityFrameworkCore;
using TodosMicroservice.WebAPI.Models;

namespace TodosMicroservice.WebAPI.Context
{
    public sealed class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Todo> Todos { get; set; }
      
    }
}
