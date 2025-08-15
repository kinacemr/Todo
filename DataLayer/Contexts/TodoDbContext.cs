using Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Contexts;
public class TodoDbContext(DbContextOptions<TodoDbContext> options) : DbContext(options)
{
    public DbSet<Todo> Todos { get; set; } = default!;
}
