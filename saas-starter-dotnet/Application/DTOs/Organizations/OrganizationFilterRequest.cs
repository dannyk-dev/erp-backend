using saas_starter_dotnet.Application.DTOs.Common;

namespace saas_starter_dotnet.Application.DTOs.Organizations;

public class OrganizationFilterRequest : BaseFilterRequest { public string? Name { get; set; } }
