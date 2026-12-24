namespace Heroes.Core.Components
{
    public interface IMenu : IComponent
    {
        IEnumerable<IMenuItem> Options { get; set; }
    }

    public class Menu : IMenu
    {
        public IEnumerable<IMenuItem> Options { get; set; }

        public Menu(IEnumerable<IMenuItem> options)
        {
            Options = options;
        }
    }
}
