using Heroes.Battle.Logic;
using Heroes.Core;

namespace Heroes.Battle
{
    public interface IInfoPanelComponent : IComponent
    {
        ISelectionAsset Selection { get; }
    }

    public class InfoPanelComponent : IInfoPanelComponent
    {
        private readonly ISelectionStore selectionStore;

        public InfoPanelComponent(ISelectionStore selectionStore)
        {
            this.selectionStore = selectionStore;
        }

        public ISelectionAsset Selection => selectionStore.SelectedAsset ?? new EmptyAsset();

        private class EmptyAsset : ISelectionAsset
        {
            public IEnumerable<(string Title, string Text)> Payload => new List<(string Title, string Text)>();
        }
    }
}
