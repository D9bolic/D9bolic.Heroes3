using Gaming.Core;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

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
