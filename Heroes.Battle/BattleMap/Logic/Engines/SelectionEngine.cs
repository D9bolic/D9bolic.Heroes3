using Gaming.Core;
using Heroes.Battle.BattleMap.Events;
using Heroes.Battle.BattleMap.Logic.Engines.SelectionAssets;
using Heroes.Battle.BattleMap.Logic.Stores;
using Heroes.Battle.BattleMap.Mapping.Assets;
using Heroes.Core.Events;
using System.Drawing;

namespace Heroes.Battle.BattleMap.Logic.Engines
{
    public interface ISelectionEngine : IBattleEngine
    {

    }

    public class SelectionEngine : ISelectionEngine, IDisposable
    {
        private readonly IEventBus _eventBus;
        private readonly ISelectionStore selectionStore;
        private readonly IBattleStore battleStore;

        private readonly IMapStore mapStore;
        private readonly IInitiativeStore initiativeStore;

        public SelectionEngine(IEventBus eventBus,
            ISelectionStore SelectionStore,
            IInitiativeStore initiativeStore,
            IBattleStore battleStore,
            IMapStore mapStore)
        {
            _eventBus = eventBus;
            this.selectionStore = SelectionStore;
            this.battleStore = battleStore;
            _eventBus.Subscribe<UnitActivatedEvent>(OnUnitActivated);
            _eventBus.Subscribe<DirectionSelectedEvent>(OnDirectionSelected, MapConstants.InputChannel);
            _eventBus.Subscribe<MovementFinishedEvent>(OnMovementFinished);
            this.mapStore = mapStore;
            this.initiativeStore = initiativeStore;
        }

        public void Dispose()
        {
            _eventBus.UnSubscribe<UnitActivatedEvent>(OnUnitActivated);
            _eventBus.UnSubscribe<DirectionSelectedEvent>(OnDirectionSelected, MapConstants.InputChannel);
            _eventBus.UnSubscribe<MovementFinishedEvent>(OnMovementFinished);
        }

        public void OnDirectionSelected(DirectionSelectedEvent args)
        {
            var memo = selectionStore.CurrentPoint;
            switch (args.Direction)
            {
                case Direction.Up:
                    memo.Y--;
                    break;
                case Direction.Down:
                    memo.Y++;
                    break;
                case Direction.Left:
                    memo.X--;
                    break;
                case Direction.Right:
                    memo.X++;
                    break;
            }

            if (!IsInMap(memo))
            {
                return;
            }

            var selection = battleStore.AttackerArmy.Union(battleStore.DefenderArmy).FirstOrDefault(x => x.Coordinate == memo);
            if (selection is not null)
            {
                selectionStore.SelectedAsset = new UnitSelectionAsset(selection);
            }
            else
            {
                selectionStore.SelectedAsset = new UnitSelectionAsset(initiativeStore.ActiveUnit);
            }

            selectionStore.CurrentPoint = memo;
            _eventBus.Publish(new ComponentRenderEvent
            {
                Component = mapStore.MapComponent,
            });
            _eventBus.Publish(new ComponentRenderEvent
            {
                Component = selectionStore.InformationComponent,
            });
        }

        private bool IsInMap(Point point)
        {

            return (point.X >= 0 && point.Y >= 0 && point.X < MapConstants.MapCollumns && point.Y < MapConstants.MapRows);
        }

        private void OnUnitActivated(UnitActivatedEvent args)
        {
            ComputeSelection(args.Unit);
            _eventBus.Publish(new ComponentRenderEvent
            {
                Component = selectionStore.InformationComponent,
            });
            _eventBus.Publish(new ComponentRenderEvent
            {
                Component = mapStore.MapComponent,
            });
        }

        private void OnMovementFinished(MovementFinishedEvent args)
        {
            ComputeSelection(args.Unit);
            _eventBus.Publish(new ComponentRenderEvent
            {
                Component = mapStore.MapComponent,
            });
        }

        private void ComputeSelection(UnitBattleAsset unit)
        {
            selectionStore.CurrentPoint = unit.Coordinate;
            selectionStore.SelectedAsset = new UnitSelectionAsset(unit);
            var enemies = battleStore.AttackerArmy.Contains(unit) ? battleStore.DefenderArmy : battleStore.AttackerArmy;
            var nearPoints = unit.Coordinate.GetPointsInSquare(1).ToArray();
            List<Point> allowedPoints;
            if (unit.HasMoved)
            {
                allowedPoints = nearPoints.Where(x => enemies.Any(enemy => enemy.Coordinate == x)).ToList();
            }
            else
            {
                allowedPoints = unit.Coordinate.GetPointsInSquare(unit.Unit.Initiative)
                    .Where(x => IsInMap(x))
                    .ToList();
            }

            if (unit.Unit.IsRanger && !unit.HasMoved && !enemies.Any(enemy => nearPoints.Contains(enemy.Coordinate)))
            {
                allowedPoints.AddRange(enemies.Select(x => x.Coordinate));
            }

            selectionStore.AllowedPoint = allowedPoints.Distinct().ToArray();
            if (!selectionStore.AllowedPoint.Any())
            {
                _eventBus.Publish(new TurnFinishedEvent());
            }
        }
    }
}
