using System;
using System.Collections.Generic;
using System.Text;

namespace Heroes.Core.Events
{
    public class EventChannelAttribute : Attribute
    {
        public string Channel { get; }

        public EventChannelAttribute(string channel)
        {
            Channel = channel;
        }
    }

    [EventChannelAttribute("Render")]
    public class ComponentRenderEvent
    {
        public IComponent component;
    }

    [EventChannelAttribute("Render")]
    public class ConductorOpenedEvent
    {
        public IConductor conductor;
    }

    [EventChannelAttribute("Render")]
    public class ConductorClosedEvent
    {
    }
}
