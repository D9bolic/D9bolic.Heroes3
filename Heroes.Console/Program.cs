using Gaming.Core;
using Heroes.Battle;
using Heroes.Battle.BattleMap.Events;
using Heroes.Battle.BattleMap.Logic;
using Heroes.Battle.Test;
using Heroes.Core;
using Microsoft.Extensions.DependencyInjection;

Console.CursorVisible = false;
var services = new ServiceCollection();
services
    .WithCoreLogic()
    .WithBattleModule()
    .WithConsoleRender();

using var serviceProvider = services.BuildServiceProvider();
var window = serviceProvider.GetRequiredService<IWindow>();
var engines = serviceProvider.GetServices<IEngine>();

var eventBus = serviceProvider.GetRequiredService<IEventBus>();
eventBus.Publish(new BattleStartEvent
{
    Attacker = new Hero1(),
    Defender = new Hero2(),
});
while (true)
{
    ConsoleKeyInfo keyInfo = Console.ReadKey(true);

    switch (keyInfo.Key)
    {
        case ConsoleKey.UpArrow:
            eventBus.Publish(new DirectionSelectedEvent
            {
                Direction = Direction.Up,
            }, window.Conductor?.InputChannel ?? string.Empty);
            break;
        case ConsoleKey.DownArrow:
            eventBus.Publish(new DirectionSelectedEvent
            {
                Direction = Direction.Down,
            }, window.Conductor?.InputChannel ?? string.Empty);
            break;
        case ConsoleKey.LeftArrow:
            eventBus.Publish(new DirectionSelectedEvent
            {
                Direction = Direction.Left,
            }, window.Conductor?.InputChannel ?? string.Empty);
            break;
        case ConsoleKey.RightArrow:
            eventBus.Publish(new DirectionSelectedEvent
            {
                Direction = Direction.Right,
            }, window.Conductor?.InputChannel ?? string.Empty);
            break;
        case ConsoleKey.Enter:
            eventBus.Publish(new ConfirmationEvent(), window.Conductor?.InputChannel ?? string.Empty);
            break;
        case ConsoleKey.Escape:
            eventBus.Publish(new CancelEvent(), window.Conductor?.InputChannel ?? string.Empty);
            return;
        case ConsoleKey.F1:
        case ConsoleKey.F2:
        case ConsoleKey.F3:
        case ConsoleKey.F4:
        case ConsoleKey.F5:
            eventBus.Publish(new ConsoleMenuItemSelectedEvent
            {
                Index = keyInfo.Key.ToString(),
                Channel = "Menu.Main",
            });
            return;
        default:
            if (char.IsDigit(keyInfo.KeyChar))
            {
                int digit = keyInfo.KeyChar - '0';
                eventBus.Publish(new ConsoleMenuItemSelectedEvent
                {
                    Index = digit.ToString(),
                    Channel = window.Conductor?.InputChannel ?? string.Empty,
                });
            }
            continue;
    }
}
