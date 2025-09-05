using saas_starter_dotnet.Application.DTOs.Auth;
using saas_starter_dotnet.Application.Flags;
using saas_starter_dotnet.Infrastructure.Entities;

namespace saas_starter_dotnet.Application.Contracts;

public interface IAuthService
{
    Task<User?> LoginAsync(string email, string password, CancellationToken ct = default);
    Task<User?> RegisterAsync(RegisterRequest request, OnboardingOptions onboarding, CancellationToken ct = default);

    Task<User>  LoginWithGoogleAsync(string idToken, CancellationToken ct = default);
    Task<User>  LoginWithAppleAsync(string idToken, CancellationToken ct = default);
}
