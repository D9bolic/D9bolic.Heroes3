using Heroes.Battle.BattleMap;
using Heroes.Battle.BattleMap.Logic;
using Heroes.Battle.BattleMap.Logic.Stores;
using Heroes.Battle.BattleMap.Mapping.Layers;
using Heroes.Core.Components;
using Microsoft.Extensions.DependencyInjection;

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
                .AsSelfWithInterfaces()
                .WithSingletonLifetime()
            );

            services.AddTransient<BattleMapConductor, BattleMapConductor>();
            services.AddTransient<Func<BattleMapConductor>>(sp => sp.GetRequiredService<BattleMapConductor>);

            return services;
        }
    }
}
