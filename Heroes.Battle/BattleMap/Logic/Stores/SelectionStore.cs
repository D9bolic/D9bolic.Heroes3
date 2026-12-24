using Heroes.Battle.BattleMap.Logic.Engines.SelectionAssets;
using System.Drawing;

namespace Heroes.Battle.BattleMap.Logic.Stores
{

    public interface ISelectionStore
    {
        ISelectedAsset SelectedAsset { get; set; }
    
        IEnumerable<Point> AllowedPoint { get; set; }
    
        IInfoPanelComponent InformationComponent { get; set; }

        Point CurrentPoint { get; set; }
    }

    public class SelectionStore : ISelectionStore
    {
        public ISelectedAsset SelectedAsset { get; set; }

        public IEnumerable<Point> AllowedPoint { get; set; }

        public IInfoPanelComponent InformationComponent { get; set; }
        public Point CurrentPoint { get; set; }
    }
}
