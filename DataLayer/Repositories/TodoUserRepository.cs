using DataLayer.Contexts;
using Domain;
using Domain.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Repositories;
public class TodoUserRepository(TodoDbContext context, UserManager<AppUser> userManager) : GenericRepository<AppUser>(context), ITodoUserRepository
{
    public IQueryable<Todo> GetAllTodosForUserAsync(string appUsersId)
    {
        return context.Todos.Include(t => t.appUser)
            .Where(t => t.appUser.Id == appUsersId);
    }

    public IQueryable<AppUser> GetAllAppUsersForTodoAsync(int todosId)
    {
        return context.Users
            .Include(a => a.todos)
            .Where(a => a.todos.Any(t => t.Id == todosId));
    }

    public async Task<bool> AssignTodoToUserAsync(string appUserId, int todosId)
    {
        var user = await userManager.Users
            .Include(u => u.todos) 
            .FirstOrDefaultAsync(u => u.Id == appUserId);

        var todo = await context.Todos
            .FirstOrDefaultAsync(t => t.Id == todosId);

        if (user == null || todo == null)
            throw new Exception("User or Todo not found");

        
        if (!user.todos.Contains(todo))
        {
            user.todos.Add(todo);
            int result = await context.SaveChangesAsync();

            return result > 0;
        }

        return false;
    }

    public async Task<bool> UnAssignTodoToUserAsync(string appUserId, int todosId)
    {
        var user = await userManager.Users
            .Include(u => u.todos) 
            .FirstOrDefaultAsync(u => u.Id == appUserId);

        var todo = await context.Todos
            .FirstOrDefaultAsync(t => t.Id == todosId);

        if (user == null || todo == null)
            throw new Exception("User or Todo not found");

        
        if (user.todos.Contains(todo))
        {
            user.todos.Remove(todo);
            int result = await context.SaveChangesAsync();

            return result > 0;
        }

        return false;
    }
}
