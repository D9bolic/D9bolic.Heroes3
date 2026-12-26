using Gaming.Core;
using Heroes.Core.Components.Menues;
using Microsoft.Extensions.DependencyInjection;

namespace Heroes.Core
{
    public static class ServiceExtensions
    {
        public static IServiceCollection WithCoreLogic(this IServiceCollection services)
        {
            services.AddSingleton<IEventBus, EventBus>();
            services.AddSingleton<IMainMenu, MainMenu>();

            return services;
        }
    }
}
