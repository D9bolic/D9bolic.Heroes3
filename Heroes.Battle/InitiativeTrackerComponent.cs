using Heroes.Battle.Logic.Stores;
using Heroes.Battle.Mapping.Assets;
using Heroes.Core;

namespace Heroes.Battle
{
    public interface IInitiativeTrackerComponent : IComponent
    {
        Queue<UnitBattleAsset> Order { get; }

        UnitBattleAsset? ActiveUnit { get; }
    }

    public class InitiativeTrackerComponent : IInitiativeTrackerComponent
    {
        private readonly IInitiativeStore store;

        public InitiativeTrackerComponent(IInitiativeStore store)
        {
            this.store = store;
        }

        public Queue<UnitBattleAsset> Order => store.Order ?? new Queue<UnitBattleAsset>();

        public UnitBattleAsset? ActiveUnit => store.ActiveUnit;
    }
}
