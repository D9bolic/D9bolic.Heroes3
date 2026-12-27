using Gaming.Core;
using Heroes.Battle.BattleMap.Events;
using Heroes.Battle.BattleMap.Utils;
using Heroes.Battle.Menues;
using Heroes.Core.Components.Menues;
using Heroes.Core.Events;

namespace Heroes.Battle.BattleMap.Menues
{
    internal class SurenderMenuItem : MenuItemBase
    {
        public SurenderMenuItem(IEventBus eventBus) : base(eventBus)
        {
        }

        public override string Id => "Battle.Map.Surrender";

        public override string Caption => "Surrender";

        public override string Channel => MapConstants.InputChannel;

        protected override void Execute()
        {
            EventBus.Publish(new TurnFinishedEvent());
        }
    }

    internal class SettingsMenuItem : MenuItemBase
    {
        private readonly Func<BattleSettingsConductor> provider;

        public SettingsMenuItem(IEventBus eventBus, Func<BattleSettingsConductor> settingsConductorProvider) : base(eventBus)
        {
            this.provider = settingsConductorProvider;
        }

        public override string Id => "Battle.Map.Setttings";

        public override string Caption => "Setttings";

        public override string Channel => MapConstants.InputChannel;

        protected override void Execute()
        {
            EventBus.Publish(new ConductorOpenedEvent
            {
                Conductor = provider(),
            });
        }
    }
}
