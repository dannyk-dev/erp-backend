using saas_starter_dotnet.Infrastructure.Entities;

namespace saas_starter_dotnet.Application.Contracts;

public interface IJwtTokenService { string CreateAccessToken(User user, Guid? orgId = null); }
