using Gaming.Core;
using Heroes.Core.Components.Menues;
using System.Collections.Concurrent;

namespace Heroes.UI.Console.Render.Common
{

    public interface IConsoleMenuDispatcher
    {
        string Register(IMenuItem item);

        void Reset();
    }

    public class ConsoleMenuDispatcher : IConsoleMenuDispatcher
    {
        private ConcurrentDictionary<string, string> _registeredMenuItems = new ();
        private ConcurrentDictionary<string, int> _counters = new ();
        private readonly IEventBus eventBus;

        public ConsoleMenuDispatcher(IEventBus eventBus)
        {
            this.eventBus = eventBus;
            eventBus.Subscribe<ConsoleMenuItemSelectedEvent>(OnMenuItemSelected);
        }

        public void Reset()
        {
            _registeredMenuItems = new ConcurrentDictionary<string, string>();
            _counters = new ConcurrentDictionary<string, int>();
        }

        public void Dispose()
        {
            eventBus.UnSubscribe<ConsoleMenuItemSelectedEvent>(OnMenuItemSelected);
        }

        public void OnMenuItemSelected(ConsoleMenuItemSelectedEvent args)
        {
            if (!_registeredMenuItems.ContainsKey(args.Index))
            {
                return;
            }

            var menuItem = _registeredMenuItems[args.Index];
            eventBus.Publish(new MenuItemSelectedEvent
            {
                Id = menuItem,
            }, args.Channel);
        }

        public string Register(IMenuItem item)
        {
            var prefix = string.IsNullOrEmpty(item.Prefix) ? string.Empty : item.Prefix;
            var counter = _counters.GetOrAdd(prefix, str => 0);
            counter++;
            _counters[prefix] = counter;
            var index = $"{prefix}{counter}";
            _registeredMenuItems.TryAdd(index, item.Id);
            return index;
        }
    }
}
