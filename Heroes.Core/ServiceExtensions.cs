using Gaming.Core;
using Microsoft.Extensions.DependencyInjection;

namespace Heroes.Core
{
    public static class ServiceExtensions
    {
        public static IServiceCollection WithCoreLogic(this IServiceCollection services)
        {
            services.AddSingleton<IEventBus, EventBus>();

            return services;
        }
    }
}
