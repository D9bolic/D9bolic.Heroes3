using Heroes.Core.Components;
using Heroes.UI.Console.Render.Battle;

namespace Heroes.UI.Console.Render.Common
{
    internal class MenuRender : ConsoleRenderBase, IComponentRender
    {
        private readonly IConsoleMenuDispatcher menuDispatcher;

        public MenuRender(IConsoleMenuDispatcher menuDispatcher)
        {
            this.menuDispatcher = menuDispatcher;
        }

        public Type ApplicableType => typeof(Menu);

        public Size Render(IComponent component, RenderWindow window)
        {
            var options = (component as Menu).Options;
            SetCursorPosition(window.Initial.X, window.Initial.Y);
            var currentCol = window.Initial.X;
            var items = options.Select((x, index) => new
            {
                MenuItem = x,
                ConsoleItem = new ConsoleMenuItem(index, x.Id),
            });
            var lines = items.Count();
            var maxCollumn = 0;
            for (int i = 0; i < lines; i++)
            {
                var item = items.ElementAt(i);

                var originBackground = ConsoleColor.Black;
                var originColor = ConsoleColor.Gray;
                System.Console.BackgroundColor = originBackground;
                System.Console.ForegroundColor = originColor;
                var text = $"{item.ConsoleItem.Index}) {item.MenuItem.Caption}";
                System.Console.Write(text);
                var currentRow = System.Console.CursorTop;
                SetCursorPosition(currentCol, currentRow + 1);
                maxCollumn = Math.Max(maxCollumn, text.Length);
            }

            menuDispatcher.Register(items.Select(x => x.ConsoleItem).ToArray());
            return new Size(maxCollumn, lines);
        }
    }
}
