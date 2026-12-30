using Heroes.Core.Logic;
using System.ComponentModel;

namespace Heroes.Core.Components.Text
{
    public interface ITextBoxComponent : IComponent
    {
        string Text { get; }
    }

    public class TextBoxComponent : NotifierBase<ITextBoxComponent>, ITextBoxComponent
    {
        private string _text;
        private readonly Action<PropertyChangedEventHandler>? _unsubscribe;
        private readonly Func<string> itemsProvider;

        public TextBoxComponent(string text)
        {
            _text = text;
        }

        public TextBoxComponent(
            Action<PropertyChangedEventHandler> subscribe,
            Action<PropertyChangedEventHandler> unsubscribe,
            Func<string> itemsProvider)
        {
            this.itemsProvider = itemsProvider;
            subscribe(OnEventTriggered);
        }

        private void OnEventTriggered(object? sender, System.ComponentModel.PropertyChangedEventArgs args) => Text = itemsProvider();

        public virtual void Dispose()
        {
            _unsubscribe?.Invoke(OnEventTriggered);
        }

        public string Text
        {
            get => _text ?? string.Empty;
            protected set
            {
                _text = value;

                OnPropertyChanged(x => x.Text);
            }
        }
    }
}
