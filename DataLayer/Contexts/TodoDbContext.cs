using Domain.Entity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Contexts;
public class TodoDbContext(DbContextOptions<TodoDbContext> options) : IdentityDbContext<AppUser>(options)
{
   
    public DbSet<Todo> Todos { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<AppUser>()
           .HasMany(a=>a.todos)
           .WithMany(t=>t.appUsers);
    }

}
