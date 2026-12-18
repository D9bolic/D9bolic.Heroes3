using Heroes.Battle.Logic;
using Heroes.Battle.Logic.Engines;
using Heroes.Battle.Logic.Stores;
using Heroes.Battle.Mapping;
using Heroes.Battle.Mapping.Layers;
using Heroes.Core;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Heroes.Battle
{
    public static class ServiceExtensions
    {
        public static IServiceCollection WithBattleModule(this IServiceCollection services)
        {
            services.AddSingleton<IBattleService, BattleService>();

            services.AddSingleton<IInitiativeStore, InitiativeStore>();
            services.AddSingleton<IBattleStore, BattleStore>();
            services.AddSingleton<ISelectionStore, SelectionStore>();
            services.AddSingleton<IMapStore, MapStore>();

            services.Scan(scan => scan
                .FromAssemblyOf<BattleService>()
                .AddClasses(classes => classes.AssignableTo<IBattleEngine>(), publicOnly: false)
                .AsImplementedInterfaces()
                .WithSingletonLifetime()
            );

            services.AddSingleton<IMapStore, MapStore>();
            services.AddTransient<IMapLayer, LandscapeLayer>();
            services.AddTransient<IMapLayer, UnitsLayer>();
            services.AddTransient<IMapLayer, AllowanceLayer>();
            services.AddTransient<IMapLayer, SelectionLayer>();

            services.Scan(scan => scan
                .FromAssemblyOf<BattleService>()
                .AddClasses(classes => classes.AssignableTo<IComponent>(), publicOnly: false)
                .AsImplementedInterfaces()
                .WithSingletonLifetime()
            );

            services.AddTransient<BattleConductor, BattleConductor>();
            services.AddTransient<Func<BattleConductor>>(sp => sp.GetRequiredService<BattleConductor>);

            return services;
        }
    }
}
