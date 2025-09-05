namespace saas_starter_dotnet.Security;

public class JwtOptions
{
    public string Issuer { get; set; } = "yourapp";
    public string Audience { get; set; } = "yourapp-client";
    public string Key { get; set; } = "replace-with-a-strong-random-key-please";
    public int AccessTokenMinutes { get; set; } = 120;
}
