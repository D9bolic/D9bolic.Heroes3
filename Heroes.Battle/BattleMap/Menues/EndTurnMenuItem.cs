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

        protected override void Execute()
        {
            EventBus.Publish(new TurnFinishedEvent());
        }
    }

}
