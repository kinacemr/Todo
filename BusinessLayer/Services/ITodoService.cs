using BusinessLayer.DTOs.Create;
using BusinessLayer.DTOs.Update;
using Domain.Entity;

namespace BusinessLayer.Services;
public interface ITodoService
{
    public Task<IEnumerable<Todo>> GetAllTodosAsync();

    public Task<Todo?> GetTodoByIdAsync(int id);

    public Task<IEnumerable<Todo>> GetTodosByCompletionStatusAsync(bool isCompleted);

    public Task<IEnumerable<Todo>> GetTodosDueBeforeAsync(DateTime dueDate);

    public Task<IEnumerable<Todo>> GetTodosCreatedAfterAsync(DateTime createdDate);

    public Task<Todo> UpdateTodoAsync(DTOUpdateRequest todo,int id);

    public Task<Todo> DeleteTodoAsync(int id);

    public Task<Todo> CreateTodoAsync(DTOCreateRequest todo);
}
