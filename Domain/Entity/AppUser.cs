using Microsoft.AspNetCore.Identity;
using System.Text.Json.Serialization;

namespace Domain.Entity;
public class AppUser : IdentityUser
{
    [JsonIgnore]
    public List<Todo> todos { get; } = [];
}
