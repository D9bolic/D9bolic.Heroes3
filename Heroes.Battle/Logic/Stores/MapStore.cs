using Gaming.Core;
using Heroes.Battle.Mapping.Assets;
using Heroes.Core;
using System.Drawing;

namespace Heroes.Battle.Logic.Stores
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
