
using Heroes.Core.Events;

[EventChannelAttribute("Input.Console")]

public class ConsoleMenuItemSelectedEvent
{
    public int Index { get; init;  }
    public string Channel { get; internal set; }
}