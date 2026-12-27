using Heroes.Battle.BattleMap.Mapping.Assets;
using Heroes.Core.Components;
using System.ComponentModel;

namespace Heroes.Battle.BattleMap.Logic.Stores
{
    public interface IMapStore : IAbstractBattleStore<IMapStore>
    {
        IEnumerable<LandscapeBattleAsset> Landscape { get; set; }
    }

    public class MapStore : BattleStoreBase<IMapStore>, IMapStore
    {
        public IEnumerable<LandscapeBattleAsset> Landscape { get; set; } = new List<LandscapeBattleAsset>();

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
