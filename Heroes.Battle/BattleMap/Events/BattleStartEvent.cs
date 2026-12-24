using Heroes.Core.Events;
using Heroes.Core.Units;

namespace Heroes.Battle.BattleMap.Events
{
    [EventChannelAttribute("Battle:Setup")]
    internal class BattleStartEvent
    {
        internal IHero Attacker { get; init; }

        internal IHero Defender { get; init; }

    }
}
