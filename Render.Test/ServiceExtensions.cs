using Heroes.UI.Console.Render;
using Microsoft.Extensions.DependencyInjection;

namespace Heroes.Core
{
    public static class ServiceExtensions
    {
        public static IServiceCollection WithConsoleRender(this IServiceCollection services)
        {
            services.AddSingleton<IRenderEngine, ConsoleRenderEngine>();
            services.AddSingleton<IRenderStore, RenderStore>();

            services.Scan(scan => scan
                .FromAssemblyOf<ConsoleRenderEngine>()
                .AddClasses(classes => classes
                        .AssignableTo<IComponentRender>()
                        , publicOnly: false)
                .AsImplementedInterfaces()
                .WithSingletonLifetime()
            );

            return services;
        }
    }
}
