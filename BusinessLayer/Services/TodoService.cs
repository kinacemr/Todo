using BusinessLayer.DTOs.Create;
using BusinessLayer.DTOs.Update;
using Domain;
using Domain.Entity;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using ValidationException = FluentValidation.ValidationException;

namespace BusinessLayer.Services;
public class TodoService(ITodoRepository todoRepository,
    IValidator<DTOUpdateRequest> Uvalidator, IValidator<DTOCreateRequest> Cvalidator) : ITodoService
{
    //private readonly IValidator<DTOUpdateRequest> _validator;
    public async Task<IEnumerable<Todo>> GetAllTodosAsync()
    {
        var data = await todoRepository.GetAll().OrderBy(x => x.Id).ToListAsync();

        return data;
    }

    public async Task<Todo?> GetTodoByIdAsync(int id)
    {
        var todo = await todoRepository.GetByIdAsync(id);

        return todo;
    }

    public async Task<IEnumerable<Todo>> GetTodosByCompletionStatusAsync(bool isCompleted)
    {
        var todos = await todoRepository.Where(x => x.IsCompleted == isCompleted)
            .OrderBy(x => x.Id).ToListAsync();

        return todos;
    }

    public async Task<IEnumerable<Todo>> GetTodosDueBeforeAsync(DateTime dueDate)
    {
        var todos = await todoRepository.Where(x => x.Due_date < dueDate).OrderBy(i => i.Due_date).ToListAsync();

        return todos;
    }
    
    public async Task<IEnumerable<Todo>> GetTodosCreatedAfterAsync(DateTime createdDate)
    {
        var todos = await todoRepository.Where(x => x.Created_date > createdDate).OrderBy(i => i.Created_date).ToListAsync();

        return todos;
    }

    public async Task<Todo> UpdateTodoAsync(DTOUpdateRequest todo,int id)
    {
        var done = await todoRepository.GetByIdAsync(id);

        var result = Uvalidator.Validate(todo);
        if(!result.IsValid)
        {
            throw new ValidationException(result.Errors);
        }

        if (done.IsCompleted && (done.Title != todo.Title))
        {
            todo.Title = done.Title;
        }

        done.Title = todo.Title;
        done.Description = todo.Description;
        done.Created_date = todo.Created_date;
        done.Due_date = todo.Due_date;
        done.IsCompleted = todo.IsCompleted;

        todoRepository.Update(done);
        return done;
    }

    public async Task<Todo> DeleteTodoAsync(int id)
    {
        var todo = await todoRepository.GetByIdAsync(id);

        todoRepository.Delete(todo);

        return todo;
    }

    public async Task<Todo> CreateTodoAsync(DTOCreateRequest todo)
    {
        var result = Cvalidator.Validate(todo);
        if (!result.IsValid)
        {
            throw new ValidationException(result.Errors);
        }

        Todo newTodo = new Todo()
        {
            Title = todo.Title,
            Description = todo.Description,
            Created_date = DateTime.Now,
            Due_date = todo.Due_date,
            IsCompleted = todo.IsCompleted
        };

        todoRepository.Create(newTodo);

        return newTodo;
    }

}
