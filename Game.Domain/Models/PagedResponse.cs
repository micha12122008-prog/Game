namespace Game.Domain.Models;

public class PagedResponse<T>
{
    public int Page { get; set; }
    public int PageSize { get; set; }

    public int Count { get; set; }
    public int TotalCount { get; set; }

    public long ExecutionTimeMs { get; set; }

    public IEnumerable<T> Data { get; set; } = [];
}