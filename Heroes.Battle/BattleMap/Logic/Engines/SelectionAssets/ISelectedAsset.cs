namespace Heroes.Battle.BattleMap.Logic.Engines.SelectionAssets
{
    public interface ISelectedAsset
    {
        IEnumerable<(string Title, string Text)> Payload { get; }
    }
}
