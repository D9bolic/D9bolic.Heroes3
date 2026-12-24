using Heroes.UI.Console;
using Heroes.UI.Console.Render;
using Heroes.UI.Console.Render.Assets;
using Heroes.UI.Console.Render.Battle;
using Heroes.UI.Console.Render.Battle.Map.Mutators;
using Heroes.UI.Console.Render.Decorators;
using Microsoft.Extensions.DependencyInjection;

namespace Heroes.Core
{
    public static class ServiceExtensions
    {
        public static IServiceCollection WithConsoleRender(this IServiceCollection services)
        {
            services.AddSingleton<IRenderEngine, ConsoleRenderEngine>();
            services.AddSingleton<IAssetStore, AssetStore>();
            services.AddSingleton<IMapMutator, MutationFactory>();
            
            services.Scan(scan => scan
                .FromAssemblyOf<ConsoleRenderEngine>()
                .AddClasses(classes => classes
                        .AssignableTo<IComponentRender>()
                        , publicOnly: false)//.NotInNamespaceOf<IDecorator>()
                .AsImplementedInterfaces()
                .WithSingletonLifetime()
            );
            /*
            services.Decorate<IComponentRender, MarginDecorator>();
            services.Decorate<IComponentRender, BorderDecorator>();
            services.Decorate<IComponentRender, MarginDecorator>();
            */
            services.AddSingleton<ICellAssetMutator, AllowanceMutator>();
            services.AddSingleton<ICellAssetMutator, AllyMutator>();
            services.AddSingleton<ICellAssetMutator, EnemyMutator>();
            services.AddSingleton<ICellAssetMutator, ActiveUnitMutator>();

            services.AddSingleton<ICellBorderMutator, AllowanceMutator>();
            services.AddSingleton<ICellBorderMutator, SelectionMutator>();

            services.AddSingleton<IConsoleMenuDispatcher, ConsoleMenuDispatcher>();
            services.AddSingleton<IWindow, ConsoleWindow>();

            return services;
        }
    }
}
