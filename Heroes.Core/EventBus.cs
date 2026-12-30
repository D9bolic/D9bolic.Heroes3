using Heroes.Core.Events;
using System.Collections.Concurrent;
using System.Reflection;

namespace Gaming.Core
{
    public interface IEventBus
    {
        void Publish<TEvent>(TEvent gameEvent, string prefix = null);

        void Subscribe<TEvent>(Action<TEvent> handler, string prefix = null);

        void UnSubscribe<TEvent>(Action<TEvent> handler, string prefix = null);
    }

    public class EventBus : IEventBus
    {
        private record Subscription(string chanel, Type type);

        private readonly ConcurrentDictionary<Subscription, List<Delegate>> _handlers = new();


        public void Publish<TEvent>(TEvent gameEvent, string prefix = null) 
        {
            var type = typeof(TEvent);
            var channel = type.GetCustomAttribute<EventChannelAttribute>().Channel;
            var subscription = new Subscription($"{(string.IsNullOrEmpty(prefix) ? string.Empty : $"{prefix}:")}{channel}", type);
            if (_handlers.TryGetValue(subscription, out var handlers))
            {
                foreach (var handler in handlers.ToArray())
                {
                    try
                    {
                        ((Action<TEvent>)handler)(gameEvent);
                    }
                    catch
                    {
                    }
                }
            }
        }

        public void Subscribe<TEvent>(Action<TEvent> handler, string prefix = null)
        {
            var type = typeof(TEvent);
            var channel = type.GetCustomAttribute<EventChannelAttribute>().Channel;
            var subscription = new Subscription($"{(string.IsNullOrEmpty(prefix) ? string.Empty : $"{prefix}:")}{channel}", type);
            var handlers = _handlers.GetOrAdd(subscription, x => new List<Delegate>());
            handlers.Add(handler);
        }

        public void UnSubscribe<TEvent>(Action<TEvent> handler, string prefix = null)
        {
            var type = typeof(TEvent);
            var channel = type.GetCustomAttribute<EventChannelAttribute>().Channel;
            var subscription = new Subscription($"{(string.IsNullOrEmpty(prefix) ? string.Empty : $"{prefix}:")}{channel}", type);
            if (_handlers.TryGetValue(subscription, out var handlers))
            {
                handlers.Remove(handler);
            }
        }
    }
}
