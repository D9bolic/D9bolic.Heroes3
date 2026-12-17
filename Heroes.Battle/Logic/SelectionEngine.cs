using Gaming.Core;
using Heroes.Battle.Events;
using Heroes.Battle.Mapping.Assets;
using Heroes.Core.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Heroes.Battle.Logic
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
            _eventBus.Publish(new ComponentRenderEvent
            {
                Component = SelectionStore.InformationComponent,
            });
        }
    }

    public interface ISelectionStore
    {
        ISelectionAsset SelectedAsset { get; set; }

        IInfoPanelComponent InformationComponent { get; set; }
    }

    public class SelectionStore : ISelectionStore
    {
        public ISelectionAsset SelectedAsset { get; set; }

        public IInfoPanelComponent InformationComponent { get; set; }
    }

    public interface ISelectionAsset
    {
        IEnumerable<(string Title, string Text)> Payload { get; }
    }

    public class UnitSelectionAsset(UnitBattleAsset unit) : ISelectionAsset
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
