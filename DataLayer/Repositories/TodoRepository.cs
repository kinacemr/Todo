using DataLayer.Contexts;
using Domain;
using Domain.Entity;

namespace DataLayer.Repositories;
public class TodoRepository(TodoDbContext context) : GenericRepository<Todo>(context), ITodoRepository
{

    public IQueryable<Todo> GetTodosByCompletionStatus(bool isCompleted)
    {
        return context.Todos.Where(todo => todo.IsCompleted == isCompleted);
    }

    public IQueryable<Todo> GetTodosDueBefore(DateTime dueDate)
    {
        return context.Todos.Where(todo => todo.Due_date < dueDate);
    }

    public IQueryable<Todo> GetTodosCreatedAfter(DateTime createdDate)
    {
        return context.Todos.Where(todo => todo.Created_date > createdDate);
    }

    
}
