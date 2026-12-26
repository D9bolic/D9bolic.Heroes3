
using Gaming.Core;
using Heroes.Core.Events;

namespace Heroes.Core.Components.Menues
{
    public interface ISliderMenu : IComponent
    {
        IEnumerable<ISliderMenuItem> Items { get; }
    }

    public class SliderMenu : ISliderMenu, IDisposable
    {
        private readonly IEventBus eventBus;
        private readonly string channel;
        private readonly IEnumerable<SliderMenuItem> _items;

        public SliderMenu(IEventBus eventBus, string channel, IEnumerable<SliderMenuItem> items)
        {
            this.eventBus = eventBus;
            this.channel = channel;
            _items = items;
            _items.FirstOrDefault()?.IsSelected = true;
            eventBus.Subscribe<DirectionSelectedEvent>(OnDirectionSelected, channel);
        }
        public void Dispose()
        {
            eventBus.UnSubscribe<DirectionSelectedEvent>(OnDirectionSelected, channel);
        }

        public void OnConfirmation(ConfirmationEvent args)
        {
            eventBus.Publish(new ConductorClosedEvent());
        }

        public void OnDirectionSelected(DirectionSelectedEvent args)
        {
            var currentItem = _items.Index().First(x => x.Item.IsSelected);
            var options = currentItem.Item.Options;
            var currentOption = options.Index().First(x => x.Item.IsSelected);
            switch (args.Direction)
            {
                case Direction.Up:
                    if (currentItem.Index <= 0)
                    {
                        break;
                    }
                    currentItem.Item.IsSelected = false;
                    _items.ElementAt(currentItem.Index - 1).IsSelected = true;
                    break;
                case Direction.Down:
                    if (currentItem.Index >= _items.Count() - 1)
                    {
                        break;
                    }

                    currentItem.Item.IsSelected = false;
                    _items.ElementAt(currentItem.Index + 1).IsSelected = true;
                    break;
                case Direction.Left:
                    if (currentOption.Index <= 0)
                    {
                        break;
                    }

                    options.ElementAt(currentItem.Index - 1).Select();
                    break;
                case Direction.Right:
                    if (currentOption.Index >= options.Count() - 1)
                    {
                        break;
                    }

                    options.ElementAt(currentItem.Index + 1).Select();
                    break;
            }
            
            eventBus.Publish(new ComponentRenderEvent
            {
                Component = this
            });
        }

        public IEnumerable<ISliderMenuItem> Items => _items;
    }

    public interface ISliderMenuItem
    {
        public string Title { get; }

        IEnumerable<ISliderOption> Options { get; }

        public bool IsSelected { get; }
    }

    public class SliderMenuItem : ISliderMenuItem
    {
        public SliderMenuItem(string title, IEnumerable<SliderOption> options)
        {
            Title = title;
            Options = options;
        }

        public string Title { get; }

        public IEnumerable<ISliderOption> Options { get; }

        public bool IsSelected { get; set; }
    }

    public interface ISliderOption
    {
        public string Title { get; }

        public bool IsSelected { get; }

        public void Select();
    }

    public class SliderOption : ISliderOption
    {
        private readonly string value;
        private readonly Func<string> settingProvider;
        private readonly Action changer;

        public SliderOption(string title, string value, Func<string> settingProvider, Action Changer)
        {
            Title = title;
            this.value = value;
            this.settingProvider = settingProvider;
            changer = Changer;
        }

        public string Title { get; }

        public bool IsSelected => value == settingProvider();

        public void Select()
        {
            changer();
        }
    }
}
