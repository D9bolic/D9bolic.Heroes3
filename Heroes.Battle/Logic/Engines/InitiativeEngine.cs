using Gaming.Core;
using Heroes.Battle.Events;
using Heroes.Battle.Logic.Stores;
using Heroes.Battle.Mapping.Assets;
using Heroes.Core;
using Heroes.Core.Events;
using System.Collections;
using static Heroes.Battle.Logic.Engines.BattleSetupEngine;

namespace Heroes.Battle.Logic.Engines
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
            _eventBus.Subscribe<UnitDiedEvent>(OnUnitDied);
            _eventBus.Subscribe<TurnFinishedEvent>(OnTurnFinished);
        }

        public void Dispose()
        {
            _eventBus.UnSubscribe<BattleSetupFinishedEvent>(OnBattleStart);
            _eventBus.UnSubscribe<UnitDiedEvent>(OnUnitDied);
            _eventBus.Subscribe<TurnFinishedEvent>(OnTurnFinished);
        }

        private void OnUnitDied(UnitDiedEvent args)
        {
            var unit = initiativeStore.Order.Dequeue();
            if (args.Unit != unit)
            {
                initiativeStore.Order = new Queue<UnitBattleAsset>(initiativeStore.Order.Where(item => item != args.Unit));
                initiativeStore.Order.Enqueue(unit);
                unit.HasMoved = false;
            }

            StartNewTurn();
        }

        private void OnTurnFinished(TurnFinishedEvent args)
        {
            var unit = initiativeStore.Order.Dequeue();
            initiativeStore.Order.Enqueue(unit);
            unit.HasMoved = false;
            StartNewTurn();
        }

        private void OnBattleStart(BattleSetupFinishedEvent args)
        {
            var list = battleStore.AttackerArmy.Union(battleStore.DefenderArmy);
            initiativeStore.Order = new Queue<UnitBattleAsset>(list.OrderByDescending(x => x.Unit.Initiative));
            StartNewTurn();
        }

        private void StartNewTurn()
        {
            initiativeStore.ActiveUnit = initiativeStore.Order.Peek();
            initiativeStore.ActiveUnit.HasCounterAttack = true;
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
}
