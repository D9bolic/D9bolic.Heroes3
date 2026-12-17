using Heroes.Battle.Mapping.Assets;

namespace Heroes.Battle.Logic.Stores
{
    public interface IBattleStore
    {
        IEnumerable<UnitBattleAsset> AttackerArmy { get; set; }

        IEnumerable<UnitBattleAsset> DefenderArmy { get; set; }
    }

    public class BattleStore : IBattleStore
    {
        public IEnumerable<UnitBattleAsset> AttackerArmy { get; set; } = new List<UnitBattleAsset>();

        public IEnumerable<UnitBattleAsset> DefenderArmy { get; set; } = new List<UnitBattleAsset>();
    }
}
