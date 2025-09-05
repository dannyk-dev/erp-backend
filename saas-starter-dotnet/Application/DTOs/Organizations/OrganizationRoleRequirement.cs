using Microsoft.AspNetCore.Authorization;
using saas_starter_dotnet.Infrastructure.Entities;

namespace saas_starter_dotnet.Application.DTOs.Organizations;

public class OrganizationRoleRequirement : IAuthorizationRequirement
{
    public OrgRole Minimum { get; }
    public OrganizationRoleRequirement(OrgRole minimum) => Minimum = minimum;
}