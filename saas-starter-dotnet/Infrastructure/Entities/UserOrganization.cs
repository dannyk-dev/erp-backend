namespace saas_starter_dotnet.Infrastructure.Entities;
public class UserOrganization
{
    public Guid UserId { get; set; }
    public Guid OrganizationId { get; set; }
    public OrgRole Role { get; set; } = OrgRole.Member;
    public DateTime JoinedUtc { get; set; } = DateTime.UtcNow;
    public User User { get; set; } = default!;
    public Organization Organization { get; set; } = default!;
}
