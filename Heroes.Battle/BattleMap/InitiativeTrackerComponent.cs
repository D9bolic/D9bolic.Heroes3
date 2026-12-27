using Gaming.Core;
using Heroes.Battle.BattleMap.Logic.Stores;
using Heroes.Battle.BattleMap.Mapping.Assets;
using Heroes.Core.Components;
using Heroes.Core.Logic;

namespace Heroes.Battle.BattleMap
{
    public interface IInitiativeTrackerComponent : IComponent
    {
        Queue<UnitBattleAsset> Order { get; }

        UnitBattleAsset? ActiveUnit { get; }
    }

    public class InitiativeTrackerComponent : NotifierBase<IInitiativeTrackerComponent>, IInitiativeTrackerComponent, IDisposable
    {
        private readonly IInitiativeStore store;

        public InitiativeTrackerComponent(IInitiativeStore store, IEventBus eventBus)
        {
            this.store = store;
            store.PropertyChanged += Rerender;
        }

        public void Dispose()
        {
            store.PropertyChanged -= Rerender;
        }

        private void Rerender(object? sender, System.ComponentModel.PropertyChangedEventArgs args) => OnPropertyChanged(x => x.ActiveUnit);

        public Queue<UnitBattleAsset> Order => store.Order ?? new Queue<UnitBattleAsset>();

        public UnitBattleAsset? ActiveUnit => store.ActiveUnit;
    }
}
