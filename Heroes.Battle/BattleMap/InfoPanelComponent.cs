using Heroes.Battle.BattleMap.Logic.Engines.SelectionAssets;
using Heroes.Battle.BattleMap.Logic.Stores;
using Heroes.Core.Components;

namespace Heroes.Battle.BattleMap
{
    public interface IInfoPanelComponent : IComponent
    {
        ISelectedAsset Selection { get; }
    }

    public class InfoPanelComponent : IInfoPanelComponent
    {
        private readonly ISelectionStore selectionStore;

        public InfoPanelComponent(ISelectionStore selectionStore)
        {
            this.selectionStore = selectionStore;
        }

        public ISelectedAsset Selection => selectionStore.SelectedAsset ?? new EmptyAsset();

        private class EmptyAsset : ISelectedAsset
        {
            public IEnumerable<(string Title, string Text)> Payload => new List<(string Title, string Text)>();
        }
    }
}
