using Heroes.Battle.BattleMap.Logic.Engines.SelectionAssets;
using System.ComponentModel;
using System.Drawing;

namespace Heroes.Battle.BattleMap.Logic.Stores
{

    public interface ISelectionStore : IAbstractBattleStore<ISelectionStore>
    {
        ISelectedAsset SelectedAsset { get; set; }
    
        IEnumerable<Point> AllowedPoint { get; set; }

        Point CurrentPoint { get; set; }
    }

    public class SelectionStore : BattleStoreBase<ISelectionStore>, ISelectionStore
    {
        public ISelectedAsset SelectedAsset { get; set; }

        public IEnumerable<Point> AllowedPoint { get; set; }

        public Point CurrentPoint { get; set; }
    }
}
