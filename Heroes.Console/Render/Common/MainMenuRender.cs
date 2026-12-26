using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Components.Menues;

namespace Heroes.UI.Console.Render.Common
{
    internal class MainMenuRender : IComponentRender
    {
        private readonly IConsoleMenuDispatcher menuDispatcher;

        public MainMenuRender(IConsoleMenuDispatcher menuDispatcher)
        {
            this.menuDispatcher = menuDispatcher;
        }

        public Type ApplicableType => typeof(IMainMenu);

        public IRenderedComponent Render(IGridCell component)
        {
            var options = (component.Component as IMainMenu).Options;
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
                ConsoleItem = new ConsoleMenuItem($"F{(index + 1).ToString()}", x.Id),
            });
            var lines = items.Count();
            var maxCollumn = 0;
            console.BackgroundColor = ConsoleColor.Black;
            console.ForegroundColor = ConsoleColor.Gray;
            for (int i = 0; i < lines; i++)
            {
                var item = items.ElementAt(i);

                var text = $"{item.ConsoleItem.Index}) {item.MenuItem.Caption} ";
                console.Write(text);
            }

            menuDispatcher.Register(items.Select(x => x.ConsoleItem).ToArray());
            return console;
        }
    }
}
