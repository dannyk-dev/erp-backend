namespace saas_starter_dotnet.Application.DTOs.Common;

public abstract class BaseFilterRequest
{
    public string? Query { get; set; }
    public string? SortBy { get; set; }
    public string SortDir { get; set; } = "asc";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
