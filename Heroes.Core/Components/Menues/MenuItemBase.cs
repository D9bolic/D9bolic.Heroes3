using Gaming.Core;
using Heroes.Core.Logic;

namespace Heroes.Core.Components.Menues
{
    public abstract class MenuItemBase : NotifierBase<IMenuItem>, IMenuItem, IDisposable
    {
        protected readonly IEventBus EventBus;

        protected MenuItemBase(IEventBus eventBus)
        {
            EventBus = eventBus;
            EventBus.Subscribe<MenuItemSelectedEvent>(OnMenuItemSelected, Channel);
        }

        public void Dispose()
        {
            EventBus.UnSubscribe<MenuItemSelectedEvent>(OnMenuItemSelected, Channel);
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

        public abstract string Channel { get; }

        public virtual string Prefix => string.Empty;

        protected abstract void Execute();
    }
}
