using Gaming.Core;
using Heroes.Battle.BattleMap.Logic.Stores;
using Heroes.Battle.BattleMap.Mapping;
using Heroes.Battle.BattleMap.Mapping.Assets;
using Heroes.Core.Components;

namespace Heroes.Battle.BattleMap
{
    public interface IInitiativeTrackerComponent : IComponent
    {
        Queue<UnitBattleAsset> Order { get; }

        UnitBattleAsset? ActiveUnit { get; }
    }

    public class InitiativeTrackerComponent : BattleComponentBase, IInitiativeTrackerComponent, IDisposable
    {
        private readonly IInitiativeStore store;

        public InitiativeTrackerComponent(IInitiativeStore store, IEventBus eventBus) : base(eventBus)
        {
            this.store = store;
            store.PropertyChanged += Rerender;
        }

        public void Dispose()
        {
            store.PropertyChanged -= Rerender;
        }


        public Queue<UnitBattleAsset> Order => store.Order ?? new Queue<UnitBattleAsset>();

        public UnitBattleAsset? ActiveUnit => store.ActiveUnit;
    }
}
