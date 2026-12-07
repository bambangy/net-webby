namespace Webby.Core.Shared
{
    public interface IResultStatus
    {
        bool IsSuccess { get; }
        string? Message { get; set; }
        IList<IErrorState> Errors { get; set; }
    }

    public interface IResultStatus<T> : IResultStatus
    {
        T? Data { get; set; }
    }

    public class ResultStatus : IResultStatus
    {
        public bool IsSuccess => Errors.Count == 0;
        public string? Message { get; set; }
        public IList<IErrorState> Errors { get; set; } = new List<IErrorState>();
    }

    public sealed class ResultStatus<T> : ResultStatus, IResultStatus<T>
    {
        public T? Data { get; set; }
    }
}
