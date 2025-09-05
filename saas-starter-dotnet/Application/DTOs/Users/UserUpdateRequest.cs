namespace saas_starter_dotnet.Application.DTOs.Users;
public class UserUpdateRequest
{
    public string? Name  { get; set; }
    public string? Password { get; set; }
    public string? Role { get; set; }
}
