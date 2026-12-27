using Gaming.Core;
using Heroes.Battle.BattleMap.Logic.Engines.SelectionAssets;
using Heroes.Battle.BattleMap.Logic.Stores;
using Heroes.Battle.BattleMap.Mapping;
using Heroes.Core.Components;

namespace Heroes.Battle.BattleMap
{
    public interface IInfoPanelComponent : IComponent
    {
        ISelectedAsset Selection { get; }
    }

    public class InfoPanelComponent : BattleComponentBase, IInfoPanelComponent, IDisposable
    {
        private readonly ISelectionStore selectionStore;

        public InfoPanelComponent(ISelectionStore selectionStore, IEventBus eventBus) : base(eventBus)
        {
            this.selectionStore = selectionStore;
            selectionStore.PropertyChanged += Rerender;
        }

        public void Dispose()
        {
            selectionStore.PropertyChanged -= Rerender;
        }

        public ISelectedAsset Selection => selectionStore.SelectedAsset ?? new EmptyAsset();

        private class EmptyAsset : ISelectedAsset
        {
            public IEnumerable<(string Title, string Text)> Payload => new List<(string Title, string Text)>();
        }
    }
}
