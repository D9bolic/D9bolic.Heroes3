using Heroes.Battle.BattleMap;
using Heroes.Core.Components;

namespace Heroes.UI.Console.Render.Battle.Map
{
    internal class InformationPanelRender : ConsoleRenderBase, IRender
    {
        public Type ApplicableType => typeof(IInfoPanelComponent);

        public Size Render(IComponent component, RenderWindow window)
        {
            var asset = (component as IInfoPanelComponent).Selection;
            var maxCollumn = 0;
            SetCursorPosition(window.Initial.X, window.Initial.Y);
            var currentCol = window.Initial.X;
            var lines = asset.Payload.Count();
            for (int i = 0; i < lines; i++)
            {
                var originBackground = ConsoleColor.Black;
                var originColor = ConsoleColor.Gray;
                System.Console.BackgroundColor = originBackground;
                System.Console.ForegroundColor = originColor;
                var element = asset.Payload.ElementAt(i);

                System.Console.Write($"{element.Title}:");
                var currentRow = System.Console.CursorTop;
                SetCursorPosition(currentCol, currentRow + 1);
                maxCollumn = Math.Max(maxCollumn, element.Title.Length + 1);

                System.Console.Write(element.Text);
                currentRow = System.Console.CursorTop;
                SetCursorPosition(currentCol, currentRow + 1);
                maxCollumn = Math.Max(maxCollumn, element.Text.Length);
                SetCursorPosition(currentCol, currentRow + 1);
            }

            var origRow = System.Console.CursorTop;

            return new Size(maxCollumn, lines * 2 + 1);
        }
    }
}
