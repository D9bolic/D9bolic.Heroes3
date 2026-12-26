
using Heroes.Core.Events;

[EventChannelAttribute("Input.Console")]

public class ConsoleMenuItemSelectedEvent
{
    public string Index { get; init;  }

    public string Channel { get; internal set; }
}