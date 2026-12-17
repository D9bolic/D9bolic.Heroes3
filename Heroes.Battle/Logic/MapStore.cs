using Gaming.Core;
using Heroes.Battle.Mapping.Assets;
using Heroes.Core;
using System.Drawing;

namespace Heroes.Battle.Logic
{
    public interface IMapStore
    {
        IEnumerable<LandscapeBattleAsset> Landscape { get; set; }

        IComponent MapComponent { get; set;  }
    }

    public class MapStore : IMapStore
    {
        public IEnumerable<LandscapeBattleAsset> Landscape { get; set; } = new List<LandscapeBattleAsset>();

        public IComponent MapComponent { get; set; }
    }

    public interface IBattleStore
    {
        IEnumerable<UnitBattleAsset> AttackerArmy { get; set; }

        IEnumerable<UnitBattleAsset> DefenderArmy { get; set; }
    }

    public class BattleStore : IBattleStore
    {
        public IEnumerable<UnitBattleAsset> AttackerArmy { get; set; } = new List<UnitBattleAsset>();

        public IEnumerable<UnitBattleAsset> DefenderArmy { get; set; } = new List<UnitBattleAsset>();
    }
}
