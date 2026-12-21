using Heroes.Battle.BattleMap.Mapping.Assets;
using Heroes.Core.Components;

namespace Heroes.Battle.BattleMap.Logic.Stores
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
}
