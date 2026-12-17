using Gaming.Core;
using Heroes.Battle.Events;
using Heroes.Battle.Logic.Stores;
using Heroes.Battle.Mapping.Assets;
using Heroes.Core.Events;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Heroes.Battle.Logic.Engines
{
    public interface ISelectionEngine : IBattleEngine
    {

    }

    public class SelectionEngine : ISelectionEngine, IDisposable
    {
        private readonly IEventBus _eventBus;
        private readonly ISelectionStore SelectionStore;
        private readonly IBattleStore battleStore;

        public SelectionEngine(IEventBus eventBus, ISelectionStore SelectionStore)
        {
            _eventBus = eventBus;
            this.SelectionStore = SelectionStore;
            this.battleStore = battleStore;
            _eventBus.Subscribe<UnitActivatedEvent>(OnUserActivated);
        }

        public void Dispose()
        {
            _eventBus.UnSubscribe<UnitActivatedEvent>(OnUserActivated);
        }

        private void OnUserActivated(UnitActivatedEvent args)
        {
            SelectionStore.SelectedAsset = new UnitSelectionAsset(args.Unit);
            SelectionStore.AllowedPoint = GetPointsInSquare(args.Unit.Coordinate, args.Unit.Unit.Initiative)
                .Where(x => x.X >=0 && x.Y >= 0 && x.X < MapConstants.MapCollumns && x.Y < MapConstants.MapRows)
                .ToArray();
            _eventBus.Publish(new ComponentRenderEvent
            {
                Component = SelectionStore.InformationComponent,
            });
        }

        public static IEnumerable<Point> GetPointsInSquare(Point center, int radius, bool includeCenter = false)
        {
            for (int dy = -radius; dy <= radius; dy++)
            {
                for (int dx = -radius; dx <= radius; dx++)
                {
                    if (!includeCenter && dx == 0 && dy == 0) continue;

                    yield return new Point(center.X + dx, center.Y + dy);
                }
            }
        }
    }

    public interface ISelectedAsset
    {
        IEnumerable<(string Title, string Text)> Payload { get; }
    }

    public class UnitSelectionAsset(UnitBattleAsset unit) : ISelectedAsset
    {
        public IEnumerable<(string Title, string Text)> Payload => new (string Title, string Text)[]
        {
            new ("Name", unit.Unit.Name),
            new ("Attack", unit.Unit.Attack.ToString()),
            new ("Defence", unit.Unit.Defence.ToString()),
            new ("Hit points", unit.Unit.HitPoints.ToString()),
            new ("Damage", $"{unit.Unit.DamageMin} - {unit.Unit.DamageMax}"),
        };
    }
}
