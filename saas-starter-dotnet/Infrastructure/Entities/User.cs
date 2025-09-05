using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace saas_starter_dotnet.Infrastructure.Entities;

public class User : Entity
{
    [MaxLength(50)]
    public string Email { get; set; } = default!;
    
    [MaxLength(100)]
    public string Name  { get; set; } = default!;
    
    [MaxLength(Int32.MaxValue)]
    [JsonIgnore]
    public string PasswordHash { get; set; } = default!;
    public Permission Permissions { get; set; } = Permission.None;
    public Guid? ActiveOrganizationId { get; set; }
    public Organization? ActiveOrganization { get; set; }

    public ICollection<UserOrganization> UserOrganizations { get; set; } = new HashSet<UserOrganization>();
    
    public void SetPassword(string password) => PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
    public bool VerifyPassword(string password) => BCrypt.Net.BCrypt.Verify(password, PasswordHash);
}
