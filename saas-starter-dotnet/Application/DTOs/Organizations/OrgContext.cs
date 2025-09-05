using saas_starter_dotnet.Application.Contracts;
using saas_starter_dotnet.Infrastructure.Entities;

namespace saas_starter_dotnet.Application.DTOs.Organizations;

public sealed class OrgContext : IOrgContext
{
    public Guid? OrganizationId { get; internal set; }
    public Organization? Organization { get; internal set; }
}