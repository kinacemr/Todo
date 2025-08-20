using Domain.Entity;

namespace BusinessLayer.Services;
public interface ITodoAppUserService
{
    Task AssignTodoToUserAsync(string appUsersId, int todosId);

    Task UnassignTodoToUserAsync(string appUsersId, int todosId);

    Task<IEnumerable<Todo>> GetTodosForUser(string appUsersId);

    Task<IEnumerable<AppUser>> GetUsersForTodos(int todosId);
}
