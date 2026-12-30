using Heroes.Core.Components;

namespace Heroes.Core.Events
{
    [EventChannelAttribute("Render")]
    public class ConductorOpenedEvent
    {
        public IConductor Conductor { get; init; }
    }

    [EventChannelAttribute("Render")]
    public class ConductorSubstitutionEvent
    {
        public IConductor Conductor { get; init; }
    }

    [EventChannelAttribute("Render")]
    public class ConductorClosedEvent
    {
    }
}
