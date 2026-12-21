using Gaming.Core;
using Heroes.Battle.BattleMap.Events;
using Heroes.Battle.BattleMap.Logic.Stores;
using Heroes.Core.Events;
using Heroes.Core.Units;

namespace Heroes.Battle.BattleMap.Logic
{
    public interface IBattleEngine
    {

    }

    public interface IBattleService
    {
        void Start(IHero Attacker, IHero Defender);

        void Finish();
    }

    public class BattleService : IBattleService, IDisposable
    {
        private readonly IEventBus _eventBus;
        private readonly IMapStore mapStore;
        private readonly IInitiativeStore initiativeStore;
        private readonly ISelectionStore selectionStore;
        private readonly Func<BattleMapConductor> conductorProvider;
        private readonly IEnumerable<IBattleEngine> engines;
        private BattleMapConductor? conductor;

        public BattleService(IEventBus eventBus,
            IMapStore mapStore,
            IInitiativeStore initiativeStore,
            Func<BattleMapConductor> conductorProvider,
            IEnumerable<IBattleEngine> engines,
            ISelectionStore selectionStore)
        {
            _eventBus = eventBus;
            this.mapStore = mapStore;
            this.initiativeStore = initiativeStore;
            this.conductorProvider = conductorProvider;
            this.engines = engines;
            this.selectionStore = selectionStore;
        }

        public void Dispose()
        {
        }

        public void Finish()
        {
            _eventBus.Publish(new ConductorClosedEvent());
        }

        public void Start(IHero Attacker, IHero Defender)
        {
            conductor = conductorProvider();
            _eventBus.Publish(new ConductorOpenedEvent
            {
                Conductor = conductor,
            });

            mapStore.MapComponent = conductor.Map;
            initiativeStore.TrackerComponent = conductor.InitiativeTracker;
            selectionStore.InformationComponent = conductor.InfoPanel;

            _eventBus.Publish(new BattleStartEvent
            {
                Attacker = Attacker,
                Defender = Defender,
            });
        }
    }
}
