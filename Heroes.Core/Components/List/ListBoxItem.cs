using Heroes.Core.Logic;

namespace Heroes.Core.Components.List
{
    public interface IListBoxItemComponent : IComponent
    {
        string Caption { get; set; }

        string Text { get; set; }
    }

    public class ListBoxItem : NotifierBase<IListBoxItemComponent>, IListBoxItemComponent
    {
        private string _caption;
        private string _text;

        public ListBoxItem(string caption, string text)
        {
            Caption = caption;
            Text = text;
        }
        public string Caption
        {
            get => _caption;
            set
            {
                _caption = value;
                OnPropertyChanged(x => x.Caption);
            }
        }

        public string Text
        {
            get => _text;
            set
            {
                _text = value;
                OnPropertyChanged(x => x.Text);
            }
        }

        public void Dispose()
        {
        }
    }
}
