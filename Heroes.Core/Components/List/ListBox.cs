using Heroes.Core.Components;
using Heroes.Core.Components.Menues;
using Heroes.Core.Logic;
using System.ComponentModel;

namespace Heroes.Core.Components.List
{
    public interface IListBoxComponent : IComponent
    {

        RenderDirection Direction { get; }

        public IEnumerable<IListBoxItem> Items { get; }
    }

    public class ListBoxComponent : NotifierBase<IListBoxComponent>, IListBoxComponent
    {
        private IEnumerable<IListBoxItem> _items;
        private readonly Action<PropertyChangedEventHandler>? _unsubscribe;
        private readonly Func<IEnumerable<IListBoxItem>> itemsProvider;

        public ListBoxComponent(RenderDirection direction,
            IEnumerable<IListBoxItem> items)
        {
            Direction = direction;
            _items = items;
        }

        public ListBoxComponent(RenderDirection direction,
            Action<PropertyChangedEventHandler> subscribe,
            Action<PropertyChangedEventHandler> unsubscribe,
            Func<IEnumerable<IListBoxItem>> itemsProvider)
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

        public IEnumerable<IListBoxItem> Items
        {
            get => _items ?? Array.Empty<IListBoxItem>();
            protected set
            {
                foreach (var item in _items ?? Array.Empty<IListBoxItem>())
                {
                    item.Dispose();
                }

                _items = value;

                OnPropertyChanged(x => x.Items);
            }
        }
    }

    public interface IListBoxItem : IComponent
    {
        string Caption { get; set; }

        string Text { get; set; }
    }

    public class ListBoxItem : NotifierBase<IListBoxItem>, IListBoxItem
    {

        public ListBoxItem(string caption, string text)
        {
            Caption = caption;
            Text = text;
        }
        public string Caption { get; set; }

        public string Text { get; set; }

        public void Dispose()
        {
        }
    }
}
