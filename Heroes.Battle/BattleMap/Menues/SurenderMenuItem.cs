using Gaming.Core;
using Heroes.Battle.BattleMap.Events;
using Heroes.Core.Components.Menues;

namespace Heroes.Battle.BattleMap.Menues
{
    public class SurenderMenuItem : MenuItemBase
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

}
