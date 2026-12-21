using Gaming.Core;

namespace Heroes.Core.Components
{
    public abstract class MenuItemBase : IMenuItem, IDisposable
    {
        protected readonly IEventBus EventBus;

        protected MenuItemBase(IEventBus eventBus)
        {
            EventBus = eventBus;
            EventBus.Subscribe<MenuItemSelectedEvent>(OnMenuItemSelected);
        }

        public void Dispose()
        {
            EventBus.UnSubscribe<MenuItemSelectedEvent>(OnMenuItemSelected);
        }

        public void OnMenuItemSelected(MenuItemSelectedEvent args)
        {
            if (Id == args.Id)
            {
                Execute();
            }
        }

        public abstract string Id { get; }

        public abstract string Caption { get; }

        protected abstract void Execute();
    }
}
