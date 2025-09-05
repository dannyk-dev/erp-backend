using saas_starter_dotnet.Infrastructure.Entities;

namespace saas_starter_dotnet.Application.Contracts;

public interface IOrgContext
{
    Guid? OrganizationId { get; }
    Organization? Organization { get; }
}