using saas_starter_dotnet.Application.DTOs.Common;

namespace saas_starter_dotnet.Application.DTOs.Users;
public class UserFilterRequest : BaseFilterRequest
{
    public string? Email { get; set; }
    public string? Name { get; set; }
}
