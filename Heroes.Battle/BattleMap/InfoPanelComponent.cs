using Gaming.Core;
using Heroes.Battle.BattleMap.Logic.Engines.SelectionAssets;
using Heroes.Battle.BattleMap.Logic.Stores;
using Heroes.Core.Components;
using Heroes.Core.Logic;

namespace Heroes.Battle.BattleMap
{
    public interface IInfoPanelComponent : IComponent
    {
        ISelectedAsset Selection { get; }
    }

    public class InfoPanelComponent : NotifierBase<IInfoPanelComponent>, IInfoPanelComponent, IDisposable
    {
        private readonly ISelectionStore selectionStore;

        public InfoPanelComponent(ISelectionStore selectionStore, IEventBus eventBus) 
        {
            this.selectionStore = selectionStore;
            selectionStore.PropertyChanged += Rerender;
        }

        public void Dispose()
        {
            selectionStore.PropertyChanged -= Rerender;
        }

        private void Rerender(object? sender, System.ComponentModel.PropertyChangedEventArgs args) => OnPropertyChanged(x => x.Selection);

        public ISelectedAsset Selection => selectionStore.SelectedAsset ?? new EmptyAsset();

        private class EmptyAsset : ISelectedAsset
        {
            public IEnumerable<(string Title, string Text)> Payload => new List<(string Title, string Text)>();
        }
    }
}
