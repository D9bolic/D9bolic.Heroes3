using Gaming.Core;
using Heroes.Core.Logic;

namespace Heroes.Core.Components.Menues
{
    public class ExitMainMenuItem : MenuItemBase
    {
        public ExitMainMenuItem(IEventBus eventBus) : base(eventBus)
        {
        }

        public override string Id => "Menu.Main.Exit";

        public override string Caption => "Exit";

        public override string Channel => "Menu.Main";

        public override string Prefix => "F";

        protected override void Execute()
        {
            Environment.Exit(0);
        }
    }
}
