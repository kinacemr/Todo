using Domain;
using Domain.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services;
public class TodoAppUserService(ITodoUserRepository todoRepository, UserManager<AppUser> userManager): ITodoAppUserService

{
    public async Task<bool> AssignTodoToUserAsync(string appUserId, int todosId)
    {
        if(await todoRepository.AssignTodoToUserAsync(appUserId, todosId))
        {
            return true;
        }

        return false;
    }

    public async Task<bool> UnassignTodoToUserAsync(string appUserId, int todosId)
    {
        if(await todoRepository.UnAssignTodoToUserAsync(appUserId, todosId))
        {
            return true;
        }

        return false;
    }

    public async Task<IEnumerable<Todo>> GetTodosForUser(string appUserId)
    {
        var todos = await todoRepository.GetAllTodosForUserAsync(appUserId).ToListAsync();
            
        return todos; 
    }

    public async Task<IEnumerable<AppUser>> GetUsersForTodos(int todosId)
    {
        var appUser = await todoRepository.GetAllAppUsersForTodoAsync(todosId).ToListAsync();
           
            
        return appUser;
    }

}
