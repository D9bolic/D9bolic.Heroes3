using Heroes.Battle.BattleMap;
using Heroes.Battle.BattleMap.Logic;
using Heroes.Battle.BattleMap.Logic.Stores;
using Heroes.Battle.BattleMap.Mapping.Layers;
using Heroes.Battle.Menues;
using Heroes.Core.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Heroes.Battle
{
    public static class ServiceExtensions
    {
        public static IServiceCollection WithBattleModule(this IServiceCollection services)
        {
            services.AddSingleton<IInitiativeStore, InitiativeStore>();
            services.AddSingleton<IBattleStore, BattleStore>();
            services.AddSingleton<ISelectionStore, SelectionStore>();
            services.AddSingleton<IMapStore, MapStore>();
            services.AddSingleton<ILandscapesStore, LandscapesStore>();
            services.AddSingleton<IBattleSettings, BattleSettings>();

            services.Scan(scan => scan
                .FromAssemblyOf<InitiativeStore>()
                .AddClasses(classes => classes.AssignableTo<IEngine>(), publicOnly: false)
                .AsImplementedInterfaces()
                .WithSingletonLifetime()
            );

            services.AddSingleton<IMapStore, MapStore>();
            services.AddSingleton<IMapLayer, LandscapeLayer>();
            services.AddSingleton<IMapLayer, UnitsLayer>();
            services.AddSingleton<IMapLayer, AllowanceLayer>();
            services.AddSingleton<IMapLayer, SelectionLayer>();

            services.Scan(scan => scan
                .FromAssemblyOf<InitiativeStore>()
                .AddClasses(classes => classes.AssignableTo<IComponent>(), publicOnly: false)
                .AsSelfWithInterfaces()
                .WithTransientLifetime()
            );

            services.Scan(scan => scan
                .FromAssemblyOf<BattleMapConductor>()
                .AddClasses(classes => classes.AssignableTo<IConductor>(), publicOnly: false)
                .AsSelfWithInterfaces()
                .WithTransientLifetime()
            );

            services.AddTransient<Func<BattleMapConductor>>(sp => sp.GetRequiredService<BattleMapConductor>);
            services.AddTransient<Func<BattleSettingsConductor>>(sp => sp.GetRequiredService<BattleSettingsConductor>);

            return services;
        }
    }
}
