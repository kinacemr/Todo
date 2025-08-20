using Microsoft.AspNetCore.Identity;

namespace Domain.Entity;
public class AppUser : IdentityUser
{
    public List<Todo> todos { get; } = [];
}
