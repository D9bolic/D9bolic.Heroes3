using Gaming.Core;
using Heroes.Battle.BattleMap.Events;
using Heroes.Battle.BattleMap.Utils;
using Heroes.Core.Components.Menues;

namespace Heroes.Battle.BattleMap.Menues
{
    public class DefenceMenuItem : MenuItemBase
    {
        public DefenceMenuItem(IEventBus eventBus) : base(eventBus)
        {
        }

        public override string Id => "Battle.Map.Unit.Defence";

        public override string Caption => "Defence";

        public override string Channel => MapConstants.InputChannel;

        protected override void Execute()
        {
            EventBus.Publish(new TurnFinishedEvent());
        }
    }

}
