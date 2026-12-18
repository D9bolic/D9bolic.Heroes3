using Gaming.Core;
using Heroes.Battle.Events;
using Heroes.Battle.Logic.Stores;
using Heroes.Core.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Heroes.Battle.Logic.Engines
{
    internal interface IMovementEngine : IBattleEngine
    {

    }

    internal class MovementEngine : IMovementEngine
    {
        private readonly IEventBus _eventBus;
        private readonly ISelectionStore selectionStore;
        private readonly IBattleStore battleStore;

        private readonly IMapStore mapStore;
        private readonly IInitiativeStore initiativeStore;

        public MovementEngine(IEventBus eventBus,
            ISelectionStore SelectionStore,
            IInitiativeStore initiativeStore,
            IBattleStore battleStore,
            IMapStore mapStore)
        {
            _eventBus = eventBus;
            this.selectionStore = SelectionStore;
            this.battleStore = battleStore;
            _eventBus.Subscribe<ConfirmationEvent>(OnConfirmation);
            this.mapStore = mapStore;
            this.initiativeStore = initiativeStore;
        }

        public void Dispose()
        {
            _eventBus.UnSubscribe<ConfirmationEvent>(OnConfirmation);
        }

        public void OnConfirmation(ConfirmationEvent args)
        {
            var currentCell = selectionStore.CurrentPoint;
            if (!selectionStore.AllowedPoint.Contains(currentCell))
            {
                return;
            }

            if (battleStore.AttackerArmy.Union(battleStore.DefenderArmy).Any(x => x.Coordinate == currentCell))
            {
                return;
            }
            
            initiativeStore.ActiveUnit!.Coordinate = currentCell;
            initiativeStore.ActiveUnit.HasMoved = true;
            _eventBus.Publish(new MovementFinishedEvent
            {
                Unit = initiativeStore.ActiveUnit,
            });
            _eventBus.Publish(new ComponentRenderEvent
            {
                Component = mapStore.MapComponent,
            });
        }
    }
}
