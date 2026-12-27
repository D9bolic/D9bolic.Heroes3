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
}
