using Gaming.Core;
using Heroes.Battle.BattleMap.Events;
using Heroes.Battle.BattleMap.Logic.Stores;
using Heroes.Battle.BattleMap.Mapping.Assets;
using Heroes.Battle.BattleMap.Utils;
using Heroes.Core.Events;
using Heroes.Core.Units;
using System.Drawing;

namespace Heroes.Battle.BattleMap.Logic.Engines
{
    public class BattleSetupEngine : IEngine, IDisposable
    {
        private readonly IEventBus _eventBus;
        private readonly IMapStore mapStore;
        private readonly IBattleStore _battleStore;
        private readonly Func<BattleMapConductor> conductorProvider;
        private readonly ILandscapesStore landscapesStore;

        public BattleSetupEngine(IEventBus eventBus,
            IMapStore mapStore,
            IBattleStore battleStore,
            Func<BattleMapConductor> conductorProvider,
            IInitiativeStore initiativeStore,
            ISelectionStore selectionStore,
            ILandscapesStore landscapesStore)
        {
            _eventBus = eventBus;
            _eventBus.Subscribe<BattleStartEvent>(OnBattleStart);
            this.mapStore = mapStore;
            _battleStore = battleStore;
            this.conductorProvider = conductorProvider;
            this.landscapesStore = landscapesStore;
        }

        public string Name => "Battle setup";

        public void Dispose()
        {
            _eventBus.UnSubscribe<BattleStartEvent>(OnBattleStart);
        }

        private void OnBattleStart(BattleStartEvent args)
        {
            var conductor = conductorProvider();

            var attackerArmy = new List<UnitBattleAsset>();
            _battleStore.AttackerArmy = SetupArmy(args.Attacker, 0);
            _battleStore.DefenderArmy = SetupArmy(args.Defender, MapConstants.MapCollumns - 1);
            var lanscapesCount = Random.Shared.Next(0, 5);
            var landscapes = new List<LandscapeBattleAsset>();
            for (int l = 0; l < lanscapesCount; l++)
            {
                var index = Random.Shared.Next(0, landscapesStore.Landscapes.Count());
                var landscape = landscapesStore.Landscapes.ElementAt(index);
                int randomRow = Random.Shared.Next(1, MapConstants.MapRows);
                int randomCol = Random.Shared.Next(1, MapConstants.MapCollumns);
                var coordinate = new Point(randomCol, randomRow);
                while (landscapes.Any(x => x.Coordinate == coordinate))
                {
                   randomRow = Random.Shared.Next(1, MapConstants.MapRows);
                   randomCol = Random.Shared.Next(1, MapConstants.MapCollumns);
                   coordinate = new Point(randomCol, randomRow);
                }

                landscapes.Add(new LandscapeBattleAsset(landscape)
                {
                    Coordinate = coordinate,
                });
            }
            mapStore.Landscape = landscapes;
            _eventBus.Publish(new ConductorOpenedEvent
            {
                Conductor = conductor,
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
            return defenderArmy;
        }
    }
}
