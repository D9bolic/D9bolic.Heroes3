using Gaming.Core;
using Heroes.Battle.Logic;
using Heroes.UI.Console;
using Heroes.UI.Console.Render;
using Heroes.UI.Console.Render.Assets;
using Heroes.UI.Console.Render.Battle;
using Heroes.UI.Console.Render.Battle.MapMutators;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Heroes.Core
{
    public static class ServiceExtensions
    {
        public static IServiceCollection WithConsoleRender(this IServiceCollection services)
        {
            services.AddSingleton<IRenderFactory, RenderFactory>();
            services.AddSingleton<IAssetStore, AssetStore>();
            services.AddSingleton<ISizeStore, SizeStore>();
            services.AddSingleton<IMapMutationFactory, MutationFactory>();
            
            services.Scan(scan => scan
                .FromAssemblyOf<RenderFactory>()
                .AddClasses(classes => classes.AssignableTo<IRender>(), publicOnly: false)
                .AsImplementedInterfaces()
                .WithSingletonLifetime()
            );
            services.AddSingleton<ICellRenderMutator, AllowanceMutator>();
            services.AddSingleton<ICellRenderMutator, AllyMutator>();
            services.AddSingleton<ICellRenderMutator, EnemyMutator>();
            services.AddSingleton<ICellRenderMutator, SelectionMutator>();
            services.AddSingleton<ICellRenderMutator, ActiveUnitMutator>();

            services.AddSingleton<IWindow, ConsoleWindow>();

            return services;
        }
    }
}
