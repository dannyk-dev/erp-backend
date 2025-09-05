namespace saas_starter_dotnet.Application.Common;
public record PagingParams(int Page = 1, int PageSize = 20) { public int Skip => (Page <= 1 ? 0 : (Page - 1) * PageSize); }
public record PagedResult<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize);
