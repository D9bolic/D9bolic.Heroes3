
using Heroes.Core.Events;

[EventChannelAttribute("Input")]

public class MenuItemSelectedEvent
{
    public string Id { get; init;  }
}