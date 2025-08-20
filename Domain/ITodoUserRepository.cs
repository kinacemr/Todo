using Domain.Entity;

namespace Domain;
public interface ITodoUserRepository : IGenericRepository<AppUser>
{
    IQueryable<Todo> GetAllTodosAsync();

    IQueryable<AppUser> GetAllAppUsersAsync();

    Task AssignTodoToUserAsync(string appUsersId, int todosId);

    Task UnAssignTodoToUserAsync(string appUsersId, int todosId);
}
