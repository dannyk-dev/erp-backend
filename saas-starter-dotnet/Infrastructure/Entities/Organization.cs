using System.ComponentModel.DataAnnotations;

namespace saas_starter_dotnet.Infrastructure.Entities;

public class Organization : Entity
{
    [MaxLength(100)]
    public string Name { get; set; } = default!;
    
    [MaxLength(100)]
    public string? ExternalId { get; set; }
    public ICollection<UserOrganization> UserOrganizations { get; set; } = new HashSet<UserOrganization>();
}
