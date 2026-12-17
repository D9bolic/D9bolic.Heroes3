using Heroes.Battle.Mapping.Models;
using System.Drawing;

namespace Heroes.Battle.Mapping.Assets
{
    public class LandscapeBattleAsset(ILandscape landscape) : IMapAsset
    {
        public string Id => landscape.Id;

        public Point Coordinate { get; set; }

        public ILandscape Landscape => landscape;
    }
}
