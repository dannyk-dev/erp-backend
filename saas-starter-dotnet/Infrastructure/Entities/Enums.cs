namespace saas_starter_dotnet.Infrastructure.Entities;

[Flags]
public enum Permission : long
{
    None = 0,
    ManageUsers = 1 << 0,
    ManageOrganizations = 1 << 1,
    ViewReports = 1 << 2,
    All = long.MaxValue
}

public enum UserRole { User=0, Admin=1 }
public enum OrgRole { Member = 0, Admin = 1 }