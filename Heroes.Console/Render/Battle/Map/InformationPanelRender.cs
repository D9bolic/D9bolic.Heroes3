using Heroes.Battle.BattleMap;
using Heroes.Core.Components.LogicalTree;

namespace Heroes.UI.Console.Render.Battle.Map
{
    internal class InformationPanelRender : IComponentRender
    {
        public Type ApplicableType => typeof(IInfoPanelComponent);

        public IRenderedComponent Render(IGridCell component)
        {
            var asset = (component.Component as IInfoPanelComponent).Selection;
            var console = new VirtualConsole
            {
                HorizontalAlligment = component.HorizontalAlligment,
                VerticalAlligment = component.VerticalAlligment,
                Span = component.Span,
            };
            var maxCollumn = 0;
            var currentCol = 0;
            var lines = asset.Payload.Count();
            var originBackground = ConsoleColor.Black;
            var originColor = ConsoleColor.Gray;
            console.BackgroundColor = originBackground;
            console.ForegroundColor = originColor;
            for (int i = 0; i < lines; i++)
            {
                var element = asset.Payload.ElementAt(i);

                console.Write($"{element.Title}:");
                var currentRow = console.CursorTop;
                console.SetCursorPosition(currentCol, currentRow + 1);
                maxCollumn = Math.Max(maxCollumn, element.Title.Length + 1);

                console.Write(element.Text);
                currentRow = console.CursorTop;
                console.SetCursorPosition(currentCol, currentRow + 1);
                maxCollumn = Math.Max(maxCollumn, element.Text.Length);
                console.SetCursorPosition(currentCol, currentRow + 1);
            }

            return console;
        }
    }
}
