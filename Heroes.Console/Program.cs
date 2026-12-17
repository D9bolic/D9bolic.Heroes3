using Gaming.Core;
using Heroes.Battle;
using Heroes.Battle.Logic;
using Heroes.Battle.Logic.Engines;
using Heroes.Battle.Logic.Stores;
using Heroes.Battle.Mapping;
using Heroes.Battle.Mapping.Layers;
using Heroes.Battle.Test;
using Heroes.Core;
using Heroes.Core.Events;
using Heroes.UI.Console;
using Heroes.UI.Console.Render;
using Heroes.UI.Console.Render.Assets;
using Heroes.UI.Console.Render.Battle;
using Heroes.UI.Console.Render.Battle.MapMutators;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddSingleton<IEventBus, EventBus>();

services.AddSingleton<IRenderFactory, RenderFactory>();
services.AddSingleton<IAssetStore, AssetStore>();
services.AddSingleton<ISizeStore, SizeStore>();

services.AddSingleton<IRender, MapRender>();
services.AddSingleton<IRender, InformationPanelRender>();
services.AddSingleton<IRender, InitiativeTrackerRender>();

services.AddSingleton<ICellRenderMutator, AllowanceMutator>();
services.AddSingleton<ICellRenderMutator, ActiveUnitMutator>();
services.AddSingleton<ICellRenderMutator, AllyMutator>();
services.AddSingleton<ICellRenderMutator, EnemyMutator>();
services.AddSingleton<ICellRenderMutator, DefaultMutator>();

services.AddSingleton<IWindow, ConsoleWindow>();

services.AddSingleton<IBattleService, BattleService>();

services.AddSingleton<IBattleEngine, InitiativeEngine>();
services.AddSingleton<IInitiativeStore, InitiativeStore>();

services.AddSingleton<IBattleEngine, SelectionEngine>();
services.AddSingleton<ISelectionStore, SelectionStore>();

services.AddSingleton<IBattleEngine, BattleSetupEngine>();
services.AddSingleton<IBattleStore, BattleStore>();

services.AddSingleton<IMapStore, MapStore>();
services.AddTransient<IMapLayer, LandscapeLayer>();
services.AddTransient<IMapLayer, UnitsLayer>(); 
services.AddTransient<IMapLayer, SelectionLayer>();

services.AddTransient<IInfoPanelComponent, InfoPanelComponent>();
services.AddTransient<IMapComponent, MapComponent>();
services.AddTransient<IInitiativeTrackerComponent, InitiativeTrackerComponent>();
services.AddTransient<BattleConductor, BattleConductor>();
services.AddTransient<Func<BattleConductor>>(sp => sp.GetRequiredService<BattleConductor>);

using var serviceProvider = services.BuildServiceProvider();
serviceProvider.GetRequiredService<IWindow>();
serviceProvider.GetRequiredService<IBattleService>().Start(new Hero1(), new Hero2());

Console.ReadKey();
