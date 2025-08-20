using API.ViewModel;
using BusinessLayer.DTOs.Create;
using BusinessLayer.DTOs.Update;
using BusinessLayer.Services;
using Domain.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Net;


namespace API.Controllers;
[Route("api/[controller]")]
[ApiController]
public class TodoController : ControllerBase
{
    private readonly ITodoService todoService;
    private readonly UserManager<AppUser> userManager;

    public TodoController(ITodoService _todoService, UserManager<AppUser> _userManager)
    {
        todoService = _todoService;
        userManager = _userManager;
    }

    [HttpGet]
    public Task<IEnumerable<Todo>> GetAll() => todoService.GetAllTodosAsync();

    [HttpGet("{id:int}")]
    public async Task<Todo?> GetTodoByIdAsync(int id)
    {
        var todo = await todoService.GetTodoByIdAsync(id);
        return todo;
    }

    [HttpGet("{isCompleted:bool}")]
    public async Task<IEnumerable<Todo>> GetTodosByCompletionStatusAsync(bool isCompleted)
    {
        var todos = await todoService.GetTodosByCompletionStatusAsync(isCompleted);

        return todos;
    }

    [HttpGet("/api/[controller]/[Action]/{dueDate:datetime}")]
    public async Task<IEnumerable<Todo>> GetTodosDueBeforeAsync(DateTime dueDate)
    {
        var todos = await todoService.GetTodosDueBeforeAsync(dueDate);

        return todos;
    }

    [HttpGet("/api/[controller]/[Action]{createdDate:datetime}")]
    public async Task<IEnumerable<Todo>> GetTodosCreatedAfterAsync(DateTime createdDate)
    {
        var todos = await todoService.GetTodosCreatedAfterAsync(createdDate);

        return todos;
    }

    [HttpPut("{id:int}")]
    public async Task<Todo> UpdateTodoAsync(DTOUpdateRequest todo, int id)
    {

        var done = await todoService.UpdateTodoAsync(todo,id);
        return done;
    }

    [HttpDelete("{id:int}")]
    public async Task<Todo> DeleteTodoAsync(int id)
    {
        var todo = await todoService.DeleteTodoAsync(id);
        return todo;
    }

    [HttpPost]
    public async Task<Todo> CreateTodoAsync(DTOCreateRequest todo)
    {
        var newTodo = await todoService.CreateTodoAsync(todo);
        return newTodo;
    }

    [HttpDelete("/api/[controller]/[Action]")]
    public async Task<Todo> ErrorTest(DTOCreateRequest todo)
    {
        throw new Exception("Custom Exception");

    }

    [HttpPost("/signin/")]
    public async Task<HttpStatusCode> SignIn(UserViewModel userViewModel)
    {
        if (ModelState.IsValid)
        {
            AppUser appUser = new AppUser
            {
                UserName = userViewModel.Email,
                Email = userViewModel.Email
                
            };
            IdentityResult result = await userManager.CreateAsync(appUser, userViewModel.Password);
            if (result.Succeeded)
                return HttpStatusCode.Created;
        }
        return HttpStatusCode.BadRequest;
    }


}
