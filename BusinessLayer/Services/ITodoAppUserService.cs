using Domain.Entity;

namespace BusinessLayer.Services;
public interface ITodoAppUserService
{
    Task<bool> AssignTodoToUserAsync(string appUserId, int todosId);

    Task<bool> UnassignTodoToUserAsync(string appUserId, int todosId);

    Task<IEnumerable<Todo>> GetTodosForUser(string appUserId);

    Task<IEnumerable<AppUser>> GetUsersForTodos(int todosId);
}
