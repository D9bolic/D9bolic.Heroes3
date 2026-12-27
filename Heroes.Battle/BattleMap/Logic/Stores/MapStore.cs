using Heroes.Battle.BattleMap.Mapping.Assets;
using Heroes.Core.Logic;
using System.ComponentModel;

namespace Heroes.Battle.BattleMap.Logic.Stores
{
    public interface IMapStore : IAbstractNorifier<IMapStore>
    {
        IEnumerable<LandscapeBattleAsset> Landscape { get; set; }
    }

    public class MapStore : NotifierBase<IMapStore>, IMapStore
    {
        public IEnumerable<LandscapeBattleAsset> Landscape { get; set; } = new List<LandscapeBattleAsset>();

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
