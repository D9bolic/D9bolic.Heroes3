using Heroes.Battle;
using Heroes.Core;

namespace Heroes.UI.Console.Render.Battle
{
    internal class InformationPanelRender : ConsoleRenderBase, IRender
    {
        private readonly ISizeStore sizeStore;

        public InformationPanelRender(ISizeStore sizeStore)
        {
            this.sizeStore = sizeStore;
        }

        public Type ApplicableType => typeof(IInfoPanelComponent);

        public void Render(IComponent component)
        {
            var asset = (component as IInfoPanelComponent).Selection;
            var maxCollumn = 0;
            SetCursorPosition(sizeStore.Width, 0);
            var currentCol = sizeStore.Width;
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
            sizeStore.Width += maxCollumn + 2;
            sizeStore.Height = Math.Max(sizeStore.Height, lines * 3);
        }
    }
}
