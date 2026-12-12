namespace Webby.Core.Shared
{
    public sealed class LogicalOperator : SmartEnum<LogicalOperator>
    {
        public LogicalOperator(string value) : base(value)
        {
        }

        public static readonly LogicalOperator And = new LogicalOperator("and");
        public static readonly LogicalOperator Or = new LogicalOperator("or");
    }

    public sealed class OperationOperator : SmartEnum<OperationOperator>
    {
        public OperationOperator(string value) : base(value)
        {
        }

        public static readonly OperationOperator Equal = new OperationOperator("eq");
        public static readonly OperationOperator NotEqual = new OperationOperator("neq");
        public static readonly OperationOperator GreaterThan = new OperationOperator("gt");
        public static readonly OperationOperator GreaterThanOrEqual = new OperationOperator("gte");
        public static readonly OperationOperator LessThan = new OperationOperator("lt");
        public static readonly OperationOperator LessThanOrEqual = new OperationOperator("lte");
        public static readonly OperationOperator Contains = new OperationOperator("contains");
        public static readonly OperationOperator StartsWith = new OperationOperator("startswith");
        public static readonly OperationOperator EndsWith = new OperationOperator("endswith");
        public static readonly OperationOperator In = new OperationOperator("in");
        public static readonly OperationOperator NotIn = new OperationOperator("notin");
        public static readonly OperationOperator Between = new OperationOperator("between");
        public static readonly OperationOperator IsNull = new OperationOperator("isnull");
        public static readonly OperationOperator IsNotNull = new OperationOperator("isnotnull");
    }

    public sealed class SortDirection : SmartEnum<SortDirection>
    {
        public SortDirection(string value) : base(value)
        {
        }

        public static readonly SortDirection Ascending = new SortDirection("asc");
        public static readonly SortDirection Descending = new SortDirection("desc");
    }
}
