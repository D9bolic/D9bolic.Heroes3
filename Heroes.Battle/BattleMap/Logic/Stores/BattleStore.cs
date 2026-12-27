using Heroes.Battle.BattleMap.Mapping.Assets;
using Heroes.Core.Logic;

namespace Heroes.Battle.BattleMap.Logic.Stores
{
    public interface IBattleStore : IAbstractNorifier<IBattleStore>
    {
        List<UnitBattleAsset> AttackerArmy { get; set; }

        List<UnitBattleAsset> DefenderArmy { get; set; }
    }

    public class BattleStore : NotifierBase<IBattleStore>, IBattleStore
    {
        public List<UnitBattleAsset> AttackerArmy { get; set; } = new List<UnitBattleAsset>();

        public List<UnitBattleAsset> DefenderArmy { get; set; } = new List<UnitBattleAsset>();
    }
}
