using Heroes.Core.Logic;

namespace Heroes.Core.Components.Menues
{
    public interface IMenu : IComponent
    {
        IEnumerable<IMenuItem> Options { get; }
    }

    public class Menu : NotifierBase<IMenu>, IMenu
    {
        public IEnumerable<IMenuItem> Options { get; }

        public Menu(IEnumerable<IMenuItem> options)
        {
            Options = options;
        }
    }
}
