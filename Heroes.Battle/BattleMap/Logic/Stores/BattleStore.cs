using Heroes.Battle.BattleMap.Mapping.Assets;

namespace Heroes.Battle.BattleMap.Logic.Stores
{
    public interface IBattleStore : IAbstractBattleStore<IBattleStore>
    {
        List<UnitBattleAsset> AttackerArmy { get; set; }

        List<UnitBattleAsset> DefenderArmy { get; set; }
    }

    public class BattleStore : BattleStoreBase<IBattleStore>, IBattleStore
    {
        public List<UnitBattleAsset> AttackerArmy { get; set; } = new List<UnitBattleAsset>();

        public List<UnitBattleAsset> DefenderArmy { get; set; } = new List<UnitBattleAsset>();
    }
}
