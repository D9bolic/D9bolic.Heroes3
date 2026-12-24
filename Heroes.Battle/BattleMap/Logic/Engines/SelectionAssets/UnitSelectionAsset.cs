using Heroes.Battle.BattleMap.Mapping.Assets;

namespace Heroes.Battle.BattleMap.Logic.Engines.SelectionAssets
{
    public class UnitSelectionAsset(UnitBattleAsset unit) : ISelectedAsset
    {
        public IEnumerable<(string Title, string Text)> Payload => new (string Title, string Text)[]
        {
            new ("Hero", unit.Hero.Name),
            new ("Unit", unit.Unit.Name),
            new ("Attack", unit.Unit.Attack.ToString()),
            new ("Defence", unit.Unit.Defence.ToString()),
            new ("Hit points", unit.HitPoints.ToString()),
            new ("Damage", $"{unit.Unit.DamageMin} - {unit.Unit.DamageMax}"),
        };
    }
}
