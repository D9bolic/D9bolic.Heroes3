using Heroes.Battle.BattleMap.Mapping.Assets;
using Heroes.Core.Logic;

namespace Heroes.Battle.BattleMap.Logic.Stores
{
    public interface IInitiativeStore : IAbstractNorifier<IInitiativeStore>
    {
        UnitBattleAsset? ActiveUnit { get; set; }

        Queue<UnitBattleAsset> Order { get; set; }
    }

    public class InitiativeStore : NotifierBase<IInitiativeStore>, IInitiativeStore
    {
        public UnitBattleAsset ActiveUnit { get; set; }

        public Queue<UnitBattleAsset> Order { get; set; }
    }
}
