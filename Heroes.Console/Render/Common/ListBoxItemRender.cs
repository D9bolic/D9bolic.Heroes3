using Heroes.Core.Components;
using Heroes.Core.Components.List;
using Heroes.Core.Components.LogicalTree;

namespace Heroes.UI.Console.Render.Common
{
    internal class ListBoxItemRender : IComponentRender
    {

        public Type ApplicableType => typeof(IListBoxItemComponent);

        public IRenderedComponent Render(IComponent component, Style style, IEnumerable<IComponentRender> renders)
        {
            var element = (component as IListBoxItemComponent);
            var console = new VirtualConsole(style);

            if (!string.IsNullOrEmpty(element.Caption))
            {
                console.Write($"{element.Caption}:");
                console.SetCursorPosition(0, 1);
            }

            console.Write(element.Text);

            return console;
        }
    }
}
