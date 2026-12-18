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
services
    .WithCoreLogic()
    .WithBattleModule()
    .WithConsoleRender();

using var serviceProvider = services.BuildServiceProvider();
serviceProvider.GetRequiredService<IWindow>();
serviceProvider.GetRequiredService<IBattleService>().Start(new Hero1(), new Hero2());

var eventBus = serviceProvider.GetRequiredService<IEventBus>();

while (true)
{
    ConsoleKeyInfo keyInfo = Console.ReadKey(true);

    switch (keyInfo.Key)
    {
        case ConsoleKey.UpArrow:
            eventBus.Publish(new DirectionSelectedEvent
            {
                Direction = Direction.Up,
            });
            break;
        case ConsoleKey.DownArrow:
            eventBus.Publish(new DirectionSelectedEvent
            {
                Direction = Direction.Down,
            });
            break;
        case ConsoleKey.LeftArrow:
            eventBus.Publish(new DirectionSelectedEvent
            {
                Direction = Direction.Left,
            });
            break;
        case ConsoleKey.RightArrow:
            eventBus.Publish(new DirectionSelectedEvent
            {
                Direction = Direction.Right,
            });
            break;
        case ConsoleKey.Enter:
            eventBus.Publish(new ConfirmationEvent());
            break;
        case ConsoleKey.Escape:
            return; // Выход из программы по нажатию Esc
    }
}
