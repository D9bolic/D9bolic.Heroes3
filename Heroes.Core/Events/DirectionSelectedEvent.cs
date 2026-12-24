
using Heroes.Core.Events;

[EventChannelAttribute("Input")]
public class DirectionSelectedEvent
{
    public Direction Direction { get; init; }
}

[EventChannelAttribute("Input")]
public class ConfirmationEvent
{
}

[EventChannelAttribute("Input")]
public class CancelEvent
{
}
