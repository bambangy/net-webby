namespace Webby.Core.Shared;

public sealed class PagedRequest
{
    public PagedFilterRequest[]? Filters { get; set; }
    public PagedSortRequest[]? Sorts { get; set; }
    public int Limit { get; set; }
    public int Offset { get; set; }
}

public sealed class PagedFilterRequest
{
    public string Field { get; set; } = string.Empty;
    public object? Value { get; set; }
    public OperationOperator Operation { get; set; } = OperationOperator.Equal;
    public LogicalOperator Logical { get; set; } = LogicalOperator.And;
    public PagedFilterRequest[]? Filters { get; set; }
}

public sealed class PagedSortRequest
{
    public string Field { get; set; } = string.Empty;
    public SortDirection Direction { get; set; } = SortDirection.Ascending;
}
