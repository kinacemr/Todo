using Domain;
using Domain.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services;
public class TodoAppUserService(ITodoUserRepository todoRepository, UserManager<AppUser> userManager): ITodoAppUserService

{
    public async Task AssignTodoToUserAsync(string appUsersId, int todosId)
    {
        await todoRepository.AssignTodoToUserAsync(appUsersId, todosId);

    }

    public async Task UnassignTodoToUserAsync(string appUsersId, int todosId)
    {
        await todoRepository.UnAssignTodoToUserAsync(appUsersId, todosId);
    }

    public async Task<IEnumerable<Todo>> GetTodosForUser(string appUserId)
    {
        var todos = await todoRepository.GetAllTodosAsync()
            .Where(t => t.appUsers.Any(a => a.Id == appUserId))
            .ToListAsync();
            
        return todos; 
    }

    public async Task<IEnumerable<AppUser>> GetUsersForTodos(int todosId)
    {
        var appUser = await todoRepository.GetAllAppUsersAsync()
            .Where(a => a.todos.Any(t => t.Id == todosId))
            .ToListAsync();
            
        return appUser;
    }
}
