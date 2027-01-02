using Heroes.Core.Components.Menues;
using Heroes.Core.Logic;
using System.ComponentModel;

namespace Heroes.Core.Components.List
{
    public interface IListBoxComponent : IComponent
    {

        RenderDirection Direction { get; }

        public IEnumerable<IListBoxItemComponent> Items { get; }
    }

    public class ListBoxComponent : NotifierBase<IListBoxComponent>, IListBoxComponent
    {
        private IEnumerable<IListBoxItemComponent> _items;
        private readonly Action<PropertyChangedEventHandler>? _unsubscribe;
        private readonly Func<IEnumerable<IListBoxItemComponent>> itemsProvider;

        public ListBoxComponent(RenderDirection direction,
            IEnumerable<IListBoxItemComponent> items)
        {
            Direction = direction;
            _items = items;
        }

        public ListBoxComponent(RenderDirection direction,
            Action<PropertyChangedEventHandler> subscribe,
            Action<PropertyChangedEventHandler> unsubscribe,
            Func<IEnumerable<IListBoxItemComponent>> itemsProvider)
        {
            Direction = direction;
            this.itemsProvider = itemsProvider;
            subscribe(OnEventTriggered);
        }

        private void OnEventTriggered(object? sender, System.ComponentModel.PropertyChangedEventArgs args) => Items = itemsProvider();

        public virtual void Dispose()
        {
            _unsubscribe?.Invoke(OnEventTriggered);
            foreach (var item in Items)
            {
                item.Dispose();
            }
        }


        public RenderDirection Direction { get; }

        public IEnumerable<IListBoxItemComponent> Items
        {
            get => _items ?? Array.Empty<IListBoxItemComponent>();
            protected set
            {
                foreach (var item in _items ?? Array.Empty<IListBoxItemComponent>())
                {
                    item.Dispose();
                }

                _items = value;

                OnPropertyChanged(x => x.Items);
            }
        }
    }
}
