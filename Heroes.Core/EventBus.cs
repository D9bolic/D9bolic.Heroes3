using Heroes.Core.Events;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Gaming.Core
{
    public interface IEventBus
    {
        void Publish<TEvent>(TEvent gameEvent);

        void Subscribe<TEvent>(Action<TEvent> handler);

        void UnSubscribe<TEvent>(Action<TEvent> handler);
    }

    public class EventBus : IEventBus
    {
        private record Subscription(string chanel, Type type);

        private readonly ConcurrentDictionary<Subscription, List<Delegate>> _handlers = new();


        public void Publish<TEvent>(TEvent gameEvent) 
        {
            var type = typeof(TEvent);
            var channel = type.GetCustomAttribute<EventChannelAttribute>().Channel;
            var subscription = new Subscription(chanel, type);
            if (_handlers.TryGetValue(subscription, out var handlers))
            {
                foreach (var handler in handlers)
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

        public void Subscribe<TEvent>(string chanel, Action<TEvent> handler)
        {
            var type = typeof(TEvent);
            var channel = type.GetCustomAttribute<EventChannelAttribute>().Channel;
            var subscription = new Subscription(chanel, type);
            handlers = _handlers.GetOrAdd(subscription, x => new List<Delegate>());

            handlers.Add(handler);
        }

        public void UnSubscribe<TEvent>(string chanel, Action<TEvent> handler)
        {
            var type = typeof(TEvent);
            var channel = type.GetCustomAttribute<EventChannelAttribute>().Channel;
            var subscription = new Subscription(chanel, type);
            if (_handlers.TryGetValue(subscription, out var handlers))
            {
                handlers.Remove(handler);
            }
        }
    }
}
