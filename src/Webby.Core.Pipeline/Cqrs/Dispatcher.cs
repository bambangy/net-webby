using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Webby.Core.Shared;
using Webby.Core.Shared.Enums;

namespace Webby.Core.Pipeline.Cqrs
{
    /// <summary>
    /// Resolves the single handler registered for a command/query's concrete type off the current
    /// (request-)scoped <see cref="IServiceProvider"/> and invokes it. Uses <c>dynamic</c> to avoid
    /// hand-rolled reflection for the generic <c>Handle</c> call — acceptable here since dispatch
    /// isn't a hot path in a modular monolith; revisit with a compiled delegate cache if it becomes one.
    /// Before invoking, validates the command/query with its <c>IValidator&lt;T&gt;</c> (FluentValidation)
    /// if a module registered one for that type — a handler is only ever reached with a valid request.
    /// </summary>
    public sealed class Dispatcher : IDispatcher
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<Dispatcher> _logger;

        public Dispatcher(IServiceProvider serviceProvider, ILogger<Dispatcher> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public async Task<IResultStatus> Send(ICommand command, CancellationToken ct = default)
        {
            var requestName = command.GetType().Name;
            _logger.LogInformation("Dispatching command {RequestType}", requestName);

            var validationErrors = await ValidateAsync(command, ct);
            if (validationErrors is not null)
            {
                _logger.LogWarning("Command {RequestType} failed validation", requestName);
                return new ResultStatus { Errors = validationErrors };
            }

            var handlerType = typeof(ICommandHandler<>).MakeGenericType(command.GetType());
            var handler = _serviceProvider.GetRequiredService(handlerType);

            return await ((dynamic)handler).Handle((dynamic)command, ct);
        }

        public async Task<IResultStatus<TResult>> Send<TResult>(ICommand<TResult> command, CancellationToken ct = default)
        {
            var requestName = command.GetType().Name;
            _logger.LogInformation("Dispatching command {RequestType}", requestName);

            var validationErrors = await ValidateAsync(command, ct);
            if (validationErrors is not null)
            {
                _logger.LogWarning("Command {RequestType} failed validation", requestName);
                return new ResultStatus<TResult> { Errors = validationErrors };
            }

            var handlerType = typeof(ICommandHandler<,>).MakeGenericType(command.GetType(), typeof(TResult));
            var handler = _serviceProvider.GetRequiredService(handlerType);

            return await ((dynamic)handler).Handle((dynamic)command, ct);
        }

        public async Task<IResultStatus<TResult>> Send<TResult>(IQuery<TResult> query, CancellationToken ct = default)
        {
            var requestName = query.GetType().Name;
            _logger.LogInformation("Dispatching query {RequestType}", requestName);

            var validationErrors = await ValidateAsync(query, ct);
            if (validationErrors is not null)
            {
                _logger.LogWarning("Query {RequestType} failed validation", requestName);
                return new ResultStatus<TResult> { Errors = validationErrors };
            }

            var handlerType = typeof(IQueryHandler<,>).MakeGenericType(query.GetType(), typeof(TResult));
            var handler = _serviceProvider.GetRequiredService(handlerType);

            return await ((dynamic)handler).Handle((dynamic)query, ct);
        }

        /// <summary>
        /// Resolves <c>IValidator&lt;TRequest&gt;</c> for the request's concrete runtime type (not
        /// known at compile time here, so dispatched through FluentValidation's non-generic
        /// <see cref="IValidator"/>/<see cref="ValidationContext{T}"/> instead of reflection+dynamic).
        /// Returns <c>null</c> when valid or when no validator is registered for that type.
        /// </summary>
        private async Task<IList<IErrorState>?> ValidateAsync(object request, CancellationToken ct)
        {
            var validatorType = typeof(IValidator<>).MakeGenericType(request.GetType());
            if (_serviceProvider.GetService(validatorType) is not IValidator validator)
            {
                return null;
            }

            var result = await validator.ValidateAsync(new ValidationContext<object>(request), ct);
            if (result.IsValid)
            {
                return null;
            }

            return result.Errors
                .Select(failure => (IErrorState)ErrorState.Make(ErrorCode.ValidationFailed, failure.ErrorMessage))
                .ToList();
        }
    }
}
