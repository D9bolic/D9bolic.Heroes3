using Heroes.Battle.BattleMap.Logic.Engines.SelectionAssets;
using Heroes.Battle.Units.Army;
using System.Drawing;

namespace Heroes.Battle.BattleMap.Mapping.Assets
{
    public interface IMapAsset : IAsset
    {
        Point Coordinate { get; set; }

        ISelectedAsset ToSelectedAsset();
    }
}
