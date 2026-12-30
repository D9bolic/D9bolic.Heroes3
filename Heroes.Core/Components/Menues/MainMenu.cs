using Gaming.Core;
using Heroes.Core.Events;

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

    public class EnginesMenuItem : MenuItemBase
    {
        private readonly Func<EnginesConductor> provider;

        public EnginesMenuItem(IEventBus eventBus, Func<EnginesConductor> provider) : base(eventBus)
        {
            this.provider = provider;
        }

        public override string Id => "Menu.Main.Engines";

        public override string Caption => "Show Engines";

        public override string Channel => "Menu.Main";

        public override string Prefix => "F";

        protected override void Execute()
        {
            EventBus.Publish(new ConductorOpenedEvent
            {
                Conductor = provider(),
            });
        }
    }
}
