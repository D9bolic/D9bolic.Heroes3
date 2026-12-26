using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Components.Menues;

namespace Heroes.UI.Console.Render.Common
{
    internal class MenuRender : IComponentRender
    {
        private readonly IConsoleMenuDispatcher menuDispatcher;

        public MenuRender(IConsoleMenuDispatcher menuDispatcher)
        {
            this.menuDispatcher = menuDispatcher;
        }

        public Type ApplicableType => typeof(IMenu);

        public IRenderedComponent Render(IGridCell component)
        {
            var options = (component.Component as IMenu).Options;
            var console = new VirtualConsole
            {
                HorizontalAlligment = component.HorizontalAlligment,
                VerticalAlligment = component.VerticalAlligment,
                Span = component.Span,
            };
            var currentCol = 0;
            var items = options.Select((x, index) => new
            {
                MenuItem = x,
                ConsoleItem = new ConsoleMenuItem(index.ToString(), x.Id),
            });
            var lines = items.Count();
            var maxCollumn = 0;
            for (int i = 0; i < lines; i++)
            {
                var item = items.ElementAt(i);

                var originBackground = ConsoleColor.Black;
                var originColor = ConsoleColor.Gray;
                console.BackgroundColor = originBackground;
                console.ForegroundColor = originColor;
                var text = $"{item.ConsoleItem.Index}) {item.MenuItem.Caption}";
                console.Write(text);
                var currentRow = console.CursorTop;
                console.SetCursorPosition(currentCol, currentRow + 1);
                maxCollumn = Math.Max(maxCollumn, text.Length);
            }

            menuDispatcher.Register(items.Select(x => x.ConsoleItem).ToArray());
            return console;
        }
    }
}
