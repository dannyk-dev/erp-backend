using saas_starter_dotnet.Application.Contracts;
using saas_starter_dotnet.Application.DTOs.Organizations;

namespace saas_starter_dotnet.Infrastructure.Middleware;

public static class OrgResolutionRegistration
{
    public static IServiceCollection AddOrgResolution(this IServiceCollection s)
    {
        s.AddScoped<IOrgContext, OrgContext>(); // one per request
        s.AddMemoryCache();
        return s;
    }

    public static IApplicationBuilder UseOrgResolution(this IApplicationBuilder app)
        => app.UseMiddleware<OrgResolutionMiddleware>();
}