using Heroes.Battle.BattleMap.Mapping.Assets;
using Heroes.Battle.BattleMap.Mapping.Models;
using Heroes.Battle.Test;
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
    public interface ILandscapesStore
    {
        IEnumerable<ILandscape> Landscapes { get; }
    }

    public class LandscapesStore : ILandscapesStore
    {
        //ToDo read from JSON
        public IEnumerable<ILandscape> Landscapes => new ILandscape[]
        {
            new Rock(),
            new Water(),
        };
    }
}
