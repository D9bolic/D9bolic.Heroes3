using Heroes.Core.Components;
using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Components.Menues;
using Heroes.UI.Console.Render.Infrastructure;

namespace Heroes.UI.Console.Render.Common
{
    internal class MenuRender : IComponentRender
    {
        private readonly IRenderStore renderStore;

        public MenuRender(IRenderStore renderStore)
        {
            this.renderStore = renderStore;
        }

        public Type ApplicableType => typeof(IMenu);

        public IRenderedComponent Render(IComponent component, Style style, IEnumerable<IComponentRender> renders)
        {
            var menu = component as IMenu;
            var options = menu!.Options;
            var console = new VirtualConsole(style);

            foreach(var item in options)
            {
                var render = renderStore.GetRender(item, renders);
                var renderedItem = render.Render(item, style, renders);
                if (menu.Direction == RenderDirection.Horizontal)
                {
                    console.CopyFrom(console.Width, 0, renderedItem);
                    console.Write(" ");
                }
                else
                {
                    console.CopyFrom(0, console.Height, renderedItem);
                }
            }

            return console;
        }
    }
}
