using Heroes.Battle.BattleMap.Mapping.Assets;
using System.ComponentModel;

namespace Heroes.Battle.BattleMap.Logic.Stores
{
    public interface IInitiativeStore : IAbstractBattleStore<IInitiativeStore>
    {
        UnitBattleAsset? ActiveUnit { get; set; }

        Queue<UnitBattleAsset> Order { get; set; }
    }

    public class InitiativeStore : BattleStoreBase<IInitiativeStore>, IInitiativeStore
    {
        public UnitBattleAsset ActiveUnit { get; set; }

        public Queue<UnitBattleAsset> Order { get; set; }
    }
}
