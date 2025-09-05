// using saas_starter_dotnet.Domain.Entities;

using saas_starter_dotnet.Infrastructure.Entities;

namespace saas_starter_dotnet.Application.DTOs.Organizations;

public class OrganizationResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string? ExternalId { get; set; }
    public static OrganizationResponse From(Organization o) => new() { Id = o.Id, Name = o.Name, ExternalId = o.ExternalId };
}
