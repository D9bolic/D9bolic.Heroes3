using Gaming.Core;

namespace Heroes.UI.Console.Render.Common
{

    public interface IConsoleMenuDispatcher
    {
        void Register(IEnumerable<ConsoleMenuItem> items);

        void Reset();
    }

    public class ConsoleMenuDispatcher : IConsoleMenuDispatcher
    {
        private Dictionary<string, string> _registeredMenuItems = new Dictionary<string, string>();
        private readonly IEventBus eventBus;

        public ConsoleMenuDispatcher(IEventBus eventBus)
        {
            this.eventBus = eventBus;
            eventBus.Subscribe<ConsoleMenuItemSelectedEvent>(OnMenuItemSelected);
        }

        public void Reset()
        {
            _registeredMenuItems = new Dictionary<string, string>();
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

        public void Register(IEnumerable<ConsoleMenuItem> items)
        {
            foreach (var item in items)
            {
                _registeredMenuItems.Add(item.Index, item.Id);
            }
        }
    }
}
