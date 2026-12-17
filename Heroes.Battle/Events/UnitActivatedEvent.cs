using Heroes.Battle.Mapping.Assets;
using Heroes.Battle.Mapping.Models;
using Heroes.Battle.Units.Army;
using Heroes.Core.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Heroes.Battle.Events
{
    [EventChannelAttribute("Battle:Unit")]
    internal class UnitActivatedEvent
    {
        internal UnitBattleAsset Unit { get; init; }
    }

    [EventChannelAttribute("Battle:Map")]
    internal class CellSelectedEvent
    {
        internal ICell Cell { get; init; }
    }
}
