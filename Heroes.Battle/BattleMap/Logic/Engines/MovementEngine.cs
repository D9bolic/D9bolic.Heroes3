using Gaming.Core;
using Heroes.Battle.BattleMap.Events;
using Heroes.Battle.BattleMap.Logic.Stores;
using Heroes.Battle.BattleMap.Mapping.Assets;
using Heroes.Battle.BattleMap.Utils;

namespace Heroes.Battle.BattleMap.Logic.Engines
{
    internal class MovementEngine : IEngine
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
            _eventBus.Subscribe<ConfirmationEvent>(OnConfirmation, MapConstants.InputChannel);
            this.mapStore = mapStore;
            this.initiativeStore = initiativeStore;
        }

        public string Name => "Movement control";

        public void Dispose()
        {
            _eventBus.UnSubscribe<ConfirmationEvent>(OnConfirmation, MapConstants.InputChannel);
        }

        public void OnConfirmation(ConfirmationEvent args)
        {
            var currentCell = selectionStore.CurrentPoint;
            if (!selectionStore.AllowedPoint.Contains(currentCell))
            {
                return;
            }

            var mapAssets = battleStore
                .AttackerArmy
                .OfType<IMapAsset>()
                .Union(battleStore.DefenderArmy)
                .Union(mapStore.Landscape);
            if (mapAssets.Any(x => x.Coordinate == currentCell))
            {
                return;
            }
            
            initiativeStore.ActiveUnit!.Coordinate = currentCell;
            initiativeStore.ActiveUnit.HasMoved = true;
            _eventBus.Publish(new MovementFinishedEvent
            {
                Unit = initiativeStore.ActiveUnit,
            });
        }
    }
}
