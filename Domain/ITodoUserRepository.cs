using Domain.Entity;

namespace Domain;
public interface ITodoUserRepository : IGenericRepository<AppUser>
{
    IQueryable<Todo> GetAllTodosForUserAsync(string appUsersId);

    IQueryable<AppUser> GetAllAppUsersForTodoAsync(int todosId);

    Task<bool> AssignTodoToUserAsync(string appUsersId, int todosId);

    Task<bool> UnAssignTodoToUserAsync(string appUsersId, int todosId);
}
