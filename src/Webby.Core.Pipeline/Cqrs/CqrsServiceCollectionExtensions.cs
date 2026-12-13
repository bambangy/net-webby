using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Webby.Core.Contract.Events;
using Webby.Core.Pipeline.Events;

namespace Webby.Core.Pipeline.Cqrs
{
    public static class CqrsServiceCollectionExtensions
    {
        private static readonly Type[] HandlerInterfaceDefinitions =
        {
            typeof(ICommandHandler<>),
            typeof(ICommandHandler<,>),
            typeof(IQueryHandler<,>),
            typeof(IDomainEventHandler<>),
            typeof(IValidator<>),
        };

        /// <summary>
        /// Scans each given assembly — a module's own <c>.Application</c> assembly; call this from
        /// that module's <c>IModule.RegisterServices</c>, e.g.
        /// <c>services.AddWebbyCqrs(typeof(SomeHandler).Assembly)</c> — for concrete classes closing
        /// <see cref="ICommandHandler{TCommand}"/>, <see cref="ICommandHandler{TCommand, TResult}"/>,
        /// <see cref="IQueryHandler{TQuery, TResult}"/>, <see cref="IDomainEventHandler{TEvent}"/> or
        /// FluentValidation's <c>IValidator&lt;T&gt;</c>, and registers each as its closed
        /// interface, scoped — no per-handler <c>services.AddScoped&lt;...&gt;()</c> line needed.
        /// Also registers <see cref="IDispatcher"/> and <see cref="IEventPublisher"/> (both
        /// scoped — they resolve handlers off the current request's <see cref="IServiceProvider"/>,
        /// so neither can be a singleton without becoming a captive dependency). Safe to call once
        /// per module.
        /// </summary>
        public static IServiceCollection AddWebbyCqrs(this IServiceCollection services, params Assembly[] assemblies)
        {
            services.AddScoped<IDispatcher, Dispatcher>();
            services.AddScoped<IEventPublisher, EventPublisher>();

            foreach (var assembly in assemblies)
            {
                foreach (var type in assembly.GetTypes())
                {
                    if (!type.IsClass || type.IsAbstract)
                    {
                        continue;
                    }

                    foreach (var @interface in type.GetInterfaces())
                    {
                        if (!@interface.IsGenericType || !HandlerInterfaceDefinitions.Contains(@interface.GetGenericTypeDefinition()))
                        {
                            continue;
                        }

                        services.AddScoped(@interface, type);
                    }
                }
            }

            return services;
        }
    }
}
