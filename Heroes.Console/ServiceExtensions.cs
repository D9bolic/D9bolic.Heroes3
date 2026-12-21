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
            services.AddSingleton<IRenderFactory, RenderFactory>();
            services.AddSingleton<IAssetStore, AssetStore>();
            services.AddSingleton<IMapMutationFactory, MutationFactory>();
            
            services.Scan(scan => scan
                .FromAssemblyOf<RenderFactory>()
                .AddClasses(classes => classes
                        .AssignableTo<IRender>()
                        .NotInNamespaceOf<IDecorator>(), publicOnly: false)
                .AsImplementedInterfaces()
                .WithSingletonLifetime()
            );

            services.Decorate<IRender, MarginDecorator>();
            services.Decorate<IRender, BorderDecorator>();
            services.Decorate<IRender, MarginDecorator>();

            services.AddSingleton<ICellRenderMutator, AllowanceMutator>();
            services.AddSingleton<ICellRenderMutator, AllyMutator>();
            services.AddSingleton<ICellRenderMutator, EnemyMutator>();
            services.AddSingleton<ICellRenderMutator, SelectionMutator>();
            services.AddSingleton<ICellRenderMutator, ActiveUnitMutator>();

            services.AddSingleton<IConsoleMenuDispatcher, ConsoleMenuDispatcher>();
            services.AddSingleton<IWindow, ConsoleWindow>();

            return services;
        }
    }
}
