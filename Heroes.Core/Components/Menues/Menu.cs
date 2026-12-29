using Heroes.Core.Logic;

namespace Heroes.Core.Components.Menues
{
    public interface IMenu : IComponent
    {
        IEnumerable<IMenuItem> Options { get; }

        RenderDirection Direction { get; }
    }

    public enum RenderDirection
    {
        Vertical,
        Horizontal,
    }

    public class Menu : NotifierBase<IMenu>, IMenu
    {
        public Menu(IEnumerable<IMenuItem> options, RenderDirection direction = RenderDirection.Vertical)
        {
            Options = options;
            Direction = direction;
        }
        public IEnumerable<IMenuItem> Options { get; }

        public RenderDirection Direction { get; }

        public void Dispose()
        {
            foreach (var item in Options)
            {
                item.Dispose();
            }
        }
    }
}
