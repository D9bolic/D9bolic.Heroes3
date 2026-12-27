using Gaming.Core;
using Heroes.Core.Logic;

namespace Heroes.Core.Components.Menues
{
    public interface IMainMenu : IComponent
    {
        IEnumerable<IMenuItem> Options { get; }
    }

    public class MainMenu : NotifierBase<IMainMenu>, IMainMenu
    {
        public IEnumerable<IMenuItem> Options { get; }

        public MainMenu(IEventBus eventBus)
        {
            Options = new IMenuItem[]
            {
                new ExitMainMenuItem(eventBus)
            };
        }
    }

    public class ExitMainMenuItem : MenuItemBase
    {
        public ExitMainMenuItem(IEventBus eventBus) : base(eventBus)
        {
        }

        public override string Id => "Menu.Main.Exit";

        public override string Caption => "Exit";

        public override string Channel => "Menu.Main";

        protected override void Execute()
        {
            Environment.Exit(0);
        }
    }
}
