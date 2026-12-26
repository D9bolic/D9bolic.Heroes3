using Heroes.Core.Events;
using Heroes.Core.Units;

namespace Heroes.Battle.BattleMap.Events
{
    [EventChannelAttribute("Adventure.Battle.Start")]
    public class BattleStartEvent
    {
        public IHero Attacker { get; init; }

        public IHero Defender { get; init; }

    }
}
