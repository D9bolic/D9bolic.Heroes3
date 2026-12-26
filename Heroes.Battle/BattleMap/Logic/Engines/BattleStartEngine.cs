using Gaming.Core;
using Heroes.Battle.BattleMap.Events;
using Heroes.Battle.BattleMap.Logic.Stores;
using Heroes.Battle.BattleMap.Mapping.Assets;
using Heroes.Core.Components;
using Heroes.Core.Events;
using Heroes.Core.Units;
using System.Drawing;

namespace Heroes.Battle.BattleMap.Logic.Engines
{
    public interface IBattleSetupEngine : IEngine
    {

    }

    public class BattleStartEngine : IBattleSetupEngine, IDisposable
    {
        private readonly IEventBus _eventBus;
        private readonly IMapStore mapStore;
        private readonly IBattleStore _battleStore;
        private readonly Func<BattleMapConductor> conductorProvider;
        private readonly IInitiativeStore initiativeStore;
        private readonly ISelectionStore selectionStore;

        public BattleStartEngine(IEventBus eventBus,
            IMapStore mapStore,
            IBattleStore battleStore,
            Func<BattleMapConductor> conductorProvider,
            IInitiativeStore initiativeStore,
            ISelectionStore selectionStore)
        {
            _eventBus = eventBus;
            _eventBus.Subscribe<BattleStartEvent>(OnBattleStart);
            this.mapStore = mapStore;
            _battleStore = battleStore;
            this.conductorProvider = conductorProvider;
            this.initiativeStore = initiativeStore;
            this.selectionStore = selectionStore;
        }

        public void Dispose()
        {
            _eventBus.UnSubscribe<BattleStartEvent>(OnBattleStart);
        }

        private void OnBattleStart(BattleStartEvent args)
        {
            var conductor = conductorProvider();

            mapStore.MapComponent = conductor.Map;
            initiativeStore.TrackerComponent = conductor.InitiativeTracker;
            selectionStore.InformationComponent = conductor.InfoPanel;
            var attackerArmy = new List<UnitBattleAsset>();
            _battleStore.AttackerArmy = SetupArmy(args.Attacker, 0);
            _battleStore.DefenderArmy = SetupArmy(args.Defender, MapConstants.MapCollumns - 1);

            _eventBus.Publish(new ConductorOpenedEvent
            {
                Conductor = conductor,
            });

            _eventBus.Publish(new ComponentRenderEvent
            {
                Component = mapStore.MapComponent,
            });
            _eventBus.Publish(new BattleSetupFinishedEvent());
        }

        private List<UnitBattleAsset> SetupArmy(IHero hero, int columnCoordinate)
        {

            var defenderArmy = new List<UnitBattleAsset>();
            for (var i = 0; i < Math.Min(MapConstants.MapRows, hero.Army.Count()); i++)
            {
                defenderArmy.Add(new UnitBattleAsset(hero.Army.ElementAt(i), hero)
                {
                    Coordinate = new Point(columnCoordinate, i),
                });
            }
            return  defenderArmy;
        }
    }
}
