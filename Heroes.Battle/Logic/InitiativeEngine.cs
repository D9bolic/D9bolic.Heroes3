using Gaming.Core;
using Heroes.Battle.Events;
using Heroes.Battle.Mapping.Assets;
using Heroes.Core;
using Heroes.Core.Events;
using static Heroes.Battle.Logic.BattleSetupEngine;

namespace Heroes.Battle.Logic
{
    public interface IInitiativeEngine : IBattleEngine
    {

    }

    public class InitiativeEngine : IInitiativeEngine, IDisposable
    {
        private readonly IEventBus _eventBus;
        private readonly IInitiativeStore initiativeStore;
        private readonly IBattleStore battleStore;

        public InitiativeEngine(IEventBus eventBus, IInitiativeStore initiativeStore, IBattleStore battleStore)
        {
            _eventBus = eventBus;
            this.initiativeStore = initiativeStore;
            this.battleStore = battleStore;
            _eventBus.Subscribe<BattleSetupFinishedEvent>(OnBattleStart);
        }

        public void Dispose()
        {
            _eventBus.UnSubscribe<BattleSetupFinishedEvent>(OnBattleStart);
        }

        private void OnBattleStart(BattleSetupFinishedEvent args)
        {
            var list = battleStore.AttackerArmy.Union(battleStore.DefenderArmy);
            initiativeStore.Order = new Queue<UnitBattleAsset>(list.OrderByDescending(x => x.Unit.Initiative));
            initiativeStore.ActiveUnit = initiativeStore.Order.Peek();
            _eventBus.Publish(new UnitActivatedEvent
            {
                Unit = initiativeStore.ActiveUnit,
            });

            _eventBus.Publish(new ComponentRenderEvent
            {
                Component = initiativeStore.TrackerComponent,
            });
        }
    }

    public interface IInitiativeStore
    {
        UnitBattleAsset? ActiveUnit { get; set; }

        Queue<UnitBattleAsset> Order { get; set; }

        IInitiativeTrackerComponent TrackerComponent { get; set; }
    }

    public class InitiativeStore : IInitiativeStore
    {
        public UnitBattleAsset ActiveUnit { get; set; }

        public Queue<UnitBattleAsset> Order { get; set; }

        public IInitiativeTrackerComponent TrackerComponent { get; set; }
    }
}
