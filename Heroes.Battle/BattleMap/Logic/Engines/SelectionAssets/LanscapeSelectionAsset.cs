using Heroes.Battle.BattleMap.Mapping.Assets;

namespace Heroes.Battle.BattleMap.Logic.Engines.SelectionAssets
{
    public class LanscapeSelectionAsset(LandscapeBattleAsset landscape) : ISelectedAsset
    {
        public IEnumerable<(string Title, string Text)> Payload => new (string Title, string Text)[]
        {
            new ("Obstacle", landscape.Landscape.Name),
        };
    }
}
