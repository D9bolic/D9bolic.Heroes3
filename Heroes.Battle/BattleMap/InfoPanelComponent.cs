using Gaming.Core;
using Heroes.Battle.BattleMap.Logic.Engines.SelectionAssets;
using Heroes.Battle.BattleMap.Logic.Stores;
using Heroes.Core.Components;
using Heroes.Core.Logic;

namespace Heroes.Battle.BattleMap
{
    public interface IInfoPanelComponent : IListBoxComponent
    {
    }

    public class InfoPanelComponent : ListBoxComponent, IInfoPanelComponent
    {
        private readonly ISelectionStore selectionStore;

        public InfoPanelComponent(ISelectionStore selectionStore, IEventBus eventBus)
            : base(Core.Components.Menues.RenderDirection.Vertical, new List<IListBoxItem>())
        {
            this.selectionStore = selectionStore;
            selectionStore.PropertyChanged += Rerender;
        }

        public override void Dispose()
        {
            selectionStore.PropertyChanged -= Rerender;
            base.Dispose();
        }

        private void Rerender(object? sender, System.ComponentModel.PropertyChangedEventArgs args)
        {
            foreach (var item in Items)
            {
                item.Dispose();
            }

            Items = selectionStore.SelectedAsset.Payload?.Select(x => new ListBoxItem(x.Title, x.Text))?.ToArray() ?? new IListBoxItem[0];
            OnPropertyChanged(x => x.Items);
        }
    }
}
