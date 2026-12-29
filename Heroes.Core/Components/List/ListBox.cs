using Heroes.Core.Components;
using Heroes.Core.Components.Menues;
using Heroes.Core.Logic;

namespace Heroes.Battle.BattleMap
{
    public interface IListBoxComponent : IComponent
    {

        RenderDirection Direction { get; }

        public IEnumerable<IListBoxItem> Items { get; }
    }

    public class ListBoxComponent : NotifierBase<IListBoxComponent>, IListBoxComponent
    {
        private IEnumerable<IListBoxItem> _items;

        public ListBoxComponent(RenderDirection direction, IEnumerable<IListBoxItem> items)
        {
            Direction = direction;
        }

        public virtual void Dispose()
        {
            foreach (var item in Items) 
            {
                item.Dispose();
            }
        }


        public RenderDirection Direction { get; }

        public IEnumerable<IListBoxItem> Items 
        {
            get => _items ?? Array.Empty<IListBoxItem>(); 
            protected set => _items = value; 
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
