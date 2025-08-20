using Domain.Entity;

namespace Domain;
public interface ITodoRepository : IGenericRepository<Todo>
{
     public IQueryable<Todo> GetTodosByCompletionStatus(bool isCompleted);
     public IQueryable<Todo> GetTodosDueBefore(DateTime dueDate);
     public IQueryable<Todo> GetTodosCreatedAfter(DateTime createdDate);

    
}
