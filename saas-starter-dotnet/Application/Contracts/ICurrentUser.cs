namespace saas_starter_dotnet.Application.Contracts;

public interface ICurrentUser
{
    Guid? UserId { get; }
}