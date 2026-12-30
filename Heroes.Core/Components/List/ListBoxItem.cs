using Heroes.Core.Logic;

namespace Heroes.Core.Components.List
{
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
