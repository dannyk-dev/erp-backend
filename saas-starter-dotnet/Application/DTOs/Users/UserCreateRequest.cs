namespace saas_starter_dotnet.Application.DTOs.Users;
public class UserCreateRequest
{
    public string Email { get; set; } = default!;
    public string Name  { get; set; } = default!;
    public string? Password { get; set; }
    public string Role { get; set; } = "USER";
}
