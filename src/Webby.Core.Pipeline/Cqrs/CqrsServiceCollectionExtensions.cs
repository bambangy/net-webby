using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Webby.Core.Pipeline.Cqrs
{
    public static class CqrsServiceCollectionExtensions
    {
        private static readonly Type[] HandlerInterfaceDefinitions =
        {
            typeof(ICommandHandler<>),
            typeof(ICommandHandler<,>),
            typeof(IQueryHandler<,>),
        };

        /// <summary>
        /// Scans each given assembly — a module's own <c>.Application</c> assembly; call this from
        /// that module's <c>IModule.RegisterServices</c>, e.g.
        /// <c>services.AddWebbyCqrs(typeof(SomeHandler).Assembly)</c> — for concrete classes closing
        /// <see cref="ICommandHandler{TCommand}"/>, <see cref="ICommandHandler{TCommand, TResult}"/>
        /// or <see cref="IQueryHandler{TQuery, TResult}"/>, and registers each as its closed
        /// interface, scoped — no per-handler <c>services.AddScoped&lt;...&gt;()</c> line needed.
        /// Also registers <see cref="IDispatcher"/> (scoped — it resolves handlers off the current
        /// request's <see cref="IServiceProvider"/>, so it can't be a singleton without becoming a
        /// captive dependency). Safe to call once per module.
        /// </summary>
        public static IServiceCollection AddWebbyCqrs(this IServiceCollection services, params Assembly[] assemblies)
        {
            services.AddScoped<IDispatcher, Dispatcher>();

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
