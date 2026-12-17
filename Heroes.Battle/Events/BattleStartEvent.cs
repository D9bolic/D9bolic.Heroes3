using Heroes.Battle.Units.Army;
using Heroes.Core.Events;
using Heroes.Core.Units;

namespace Heroes.Battle.Events
{
    [EventChannelAttribute("Battle:Setup")]
    internal class BattleStartEvent
    {
        internal IHero Attacker { get; init; }

        internal IHero Defender { get; init; }

    }
}
