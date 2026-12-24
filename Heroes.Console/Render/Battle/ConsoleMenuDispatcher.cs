using Gaming.Core;

namespace Heroes.UI.Console.Render.Battle
{

    public record ConsoleMenuItem(int Index, string Id);

    public interface IConsoleMenuDispatcher
    {
        void Register(IEnumerable<ConsoleMenuItem> items);
    }

    public class ConsoleMenuDispatcher : IConsoleMenuDispatcher 
    { 
        private Dictionary<int, string> ConsoleMenu = new Dictionary<int, string>();
        private readonly IEventBus eventBus;

        public ConsoleMenuDispatcher(IEventBus eventBus)
        {
            this.eventBus = eventBus;
            eventBus.Subscribe<ConsoleMenuItemSelectedEvent>(OnMenuItemSelected);
        }

        public void Dispose()
        {
            eventBus.UnSubscribe<ConsoleMenuItemSelectedEvent>(OnMenuItemSelected);
        }

        public void OnMenuItemSelected(ConsoleMenuItemSelectedEvent args)
        {
            if (!ConsoleMenu.ContainsKey(args.Index))
            {
                return;
            }

            var menuItem = ConsoleMenu[args.Index];
            eventBus.Publish(new MenuItemSelectedEvent
            {
                Id = menuItem,
            }, args.Channel);
        }

        public void Register(IEnumerable<ConsoleMenuItem> items)
        {
            ConsoleMenu = items.ToDictionary(x => x.Index, x => x.Id);
        }
    }
}
