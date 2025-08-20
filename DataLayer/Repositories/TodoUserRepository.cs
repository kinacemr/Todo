using DataLayer.Contexts;
using Domain;
using Domain.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Repositories;
public class TodoUserRepository(TodoDbContext context, UserManager<AppUser> userManager) : GenericRepository<AppUser>(context), ITodoUserRepository
{
    public IQueryable<Todo> GetAllTodosAsync()
    {
        return context.Todos.Include(t => t.appUsers);
    }

    public  IQueryable<AppUser> GetAllAppUsersAsync()
    {
        return context.Users.Include(a => a.todos);
    }

    public async Task AssignTodoToUserAsync(string appUsersId, int todosId)
    {
        var user = await userManager.Users
            .Include(u => u.todos) // Include existing todos
            .FirstOrDefaultAsync(u => u.Id == appUsersId);

        var todo = await context.Todos
            .FirstOrDefaultAsync(t => t.Id == todosId);

        if (user == null || todo == null)
            throw new Exception("User or Todo not found");

        // Avoid duplicates
        if (!user.todos.Contains(todo))
        {
            user.todos.Add(todo);
            await context.SaveChangesAsync();
        }
    }

    public async Task UnAssignTodoToUserAsync(string appUsersId, int todosId)
    {
        var user = await userManager.Users
            .Include(u => u.todos) // Include existing todos
            .FirstOrDefaultAsync(u => u.Id == appUsersId);

        var todo = await context.Todos
            .FirstOrDefaultAsync(t => t.Id == todosId);

        if (user == null || todo == null)
            throw new Exception("User or Todo not found");

        // Avoid duplicates
        if (user.todos.Contains(todo))
        {
            user.todos.Remove(todo);
            await context.SaveChangesAsync();
        }
    }
}
