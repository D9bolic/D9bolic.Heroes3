using Gaming.Core;
using Heroes.Core.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Heroes.Core
{
    public static class ServiceExtensions
    {
        public static IServiceCollection WithCoreLogic(this IServiceCollection services)
        {
            services.AddSingleton<IEventBus, EventBus>();
            services.Scan(scan => scan
                .FromAssemblyOf<Window>()
                .AddClasses(classes => classes.AssignableTo<IComponent>(), publicOnly: false)
                .AsSelfWithInterfaces()
                .WithTransientLifetime()
            );

            services.Scan(scan => scan
                .FromAssemblyOf<Window>()
                .AddClasses(classes => classes.AssignableTo<IConductor>(), publicOnly: false)
                .AsSelfWithInterfaces()
                .WithTransientLifetime()
            );

            services.AddTransient<Func<EnginesConductor>>(sp => sp.GetRequiredService<EnginesConductor>);
            return services;
        }
    }
}
