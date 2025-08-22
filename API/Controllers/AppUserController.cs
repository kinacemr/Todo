using API.ViewModel;
using BusinessLayer.Services;
using Domain.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace API.Controllers;
[Route("api/[controller]/[Action]")]
[ApiController]
public class AppUserController : ControllerBase
{


    private readonly UserManager<AppUser> userManager;
    private readonly ITodoAppUserService todoAppUserService;

    public AppUserController( UserManager<AppUser> _userManager, ITodoAppUserService _todoAppUserService)
    {
        userManager = _userManager;
        todoAppUserService = _todoAppUserService;
    }

    [HttpPost("/[controller]/[Action]")]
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

    [HttpGet("/[controller]/[Action]")]
    public async Task<IEnumerable<Todo>> GetTodosForUsers(string appUserId)
    {
        var todos = await todoAppUserService.GetTodosForUser(appUserId);

        return todos;
    }

    [HttpGet("/[controller]/[Action]")]
    public async Task<IEnumerable<AppUser>> GetUsersForTodos(int todosId)
    {
        var users = await todoAppUserService.GetUsersForTodos(todosId);

        return users;
    }

    [HttpPost, ActionName("Assign")]
    public async Task<HttpStatusCode> AssignTodoToUserAsync(string appUserId, int todosId)
    {
        if(await todoAppUserService.AssignTodoToUserAsync(appUserId,todosId))
        {
            return HttpStatusCode.Accepted;
        }

        return HttpStatusCode.BadRequest;
        
    }

    [HttpPost, ActionName("Unassign"), Authorize]
    public async Task<HttpStatusCode> UnassignTodoToUserAsync(string appUserId, int todosId)
    {
        if (await todoAppUserService.UnassignTodoToUserAsync(appUserId, todosId))
        {
            return HttpStatusCode.Accepted;
        }

        return HttpStatusCode.BadRequest;

    }
}
