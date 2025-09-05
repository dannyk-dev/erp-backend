// using YourApp.Domain.Entities;

using saas_starter_dotnet.Infrastructure.Entities;

namespace saas_starter_dotnet.Application.DTOs.Users;
public class UserResponse
{
    public Guid Id { get; set; }
    public string Email { get; set; } = default!;
    public string Name  { get; set; } = default!;
    public int    Permissions { get; set; }
    public static UserResponse From(User u) => new() { Id = u.Id, Email = u.Email, Name = u.Name, Permissions = (int)u.Permissions };
}
