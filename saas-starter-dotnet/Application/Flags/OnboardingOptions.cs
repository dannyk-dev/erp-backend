namespace saas_starter_dotnet.Application.Flags;

public sealed class OnboardingOptions
{
    /// <summary>
    /// If true, when a user registers, a default Organization is created and the user is added as Admin.
    /// </summary>
    public bool CreateDefaultOrganizationOnSignup { get; set; } = true;

    /// <summary>
    /// Optional prefix for the auto-generated org name.
    /// </summary>
    public string DefaultOrgNamePrefix { get; set; } = "My";
}
