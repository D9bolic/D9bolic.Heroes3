using Heroes.Battle.BattleMap.Logic.Engines.SelectionAssets;
using Heroes.Battle.BattleMap.Mapping.Models;
using System.ComponentModel;
using System.Drawing;

namespace Heroes.Battle.BattleMap.Mapping.Assets
{
    public class LandscapeBattleAsset(ILandscape landscape) : IMapAsset
    {
        public string Id => landscape.Id;

        public Point Coordinate { get; set; }

        public ILandscape Landscape => landscape;

        public event PropertyChangedEventHandler? PropertyChanged;

        public void Dispose()
        {
            landscape.Dispose();
        }

        public ISelectedAsset ToSelectedAsset() => new LanscapeSelectionAsset(this);
    }
}
