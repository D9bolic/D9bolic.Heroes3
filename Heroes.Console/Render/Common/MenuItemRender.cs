using Heroes.Core.Components;
using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Components.Menues;

namespace Heroes.UI.Console.Render.Common
{
    internal class MenuItemRender : IComponentRender
    {
        private readonly IConsoleMenuDispatcher menuDispatcher;

        public MenuItemRender(IConsoleMenuDispatcher menuDispatcher)
        {
            this.menuDispatcher = menuDispatcher;
        }

        public Type ApplicableType => typeof(IMenuItem);

        public IRenderedComponent Render(IComponent component, Style style, IEnumerable<IComponentRender> renders)
        {
            var item = (component as IMenuItem);
            var console = new VirtualConsole(style);

            var index = menuDispatcher.Register(item);
            var originBackground = RgbColor.Black;
            var originColor = RgbColor.Gray;
            console.BackgroundColor = originBackground;
            console.ForegroundColor = originColor;
            var text = $"{index}) {item.Caption}";
            console.Write(text);
            var currentRow = console.CursorTop;

            return console;
        }
    }
}
