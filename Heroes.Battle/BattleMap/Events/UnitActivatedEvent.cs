using Heroes.Battle.BattleMap.Mapping.Assets;
using Heroes.Core.Events;

namespace Heroes.Battle.BattleMap.Events
{
    [EventChannelAttribute("Battle:Unit")]
    internal class UnitActivatedEvent
    {
        internal UnitBattleAsset Unit { get; init; }
    }

    [EventChannelAttribute("Battle")]
    internal class TurnFinishedEvent
    {
    }

    [EventChannelAttribute("Battle")]
    internal class UnitDiedEvent
    {
        public UnitBattleAsset Unit { get; set; }
    }

    [EventChannelAttribute("Battle:Unit")]
    internal class MovementFinishedEvent
    {
        public UnitBattleAsset Unit { get; set; }
    }
}
