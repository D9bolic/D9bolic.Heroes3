using Gaming.Core;
using Heroes.Battle.BattleMap.Events;
using Heroes.Core.Components;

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
