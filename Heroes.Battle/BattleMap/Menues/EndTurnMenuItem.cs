using Gaming.Core;
using Heroes.Battle.BattleMap.Events;
using Heroes.Battle.BattleMap.Utils;
using Heroes.Core.Components.Menues;

namespace Heroes.Battle.BattleMap.Menues
{
    public class EndTurnMenuItem : MenuItemBase
    {
        public EndTurnMenuItem(IEventBus eventBus) : base(eventBus)
        {
        }

        public override string Id => "Battle.Map.Turn.End";

        public override string Caption => "End turn";

        public override string Channel => MapConstants.InputChannel;

        protected override void Execute()
        {
            EventBus.Publish(new TurnFinishedEvent());
        }
    }
}
