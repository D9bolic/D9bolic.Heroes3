using Heroes.Battle.BattleMap;
using Heroes.Core.Components;
using Heroes.UI.Console.Render.Assets;

namespace Heroes.UI.Console.Render.Battle.Map
{
    internal class InitiativeTrackerRender : ConsoleRenderBase, IRender
    {
        private readonly IAssetStore assetStore;

        public InitiativeTrackerRender(IAssetStore assetStore)
        {
            this.assetStore = assetStore;
        }

        public Type ApplicableType => typeof(IInitiativeTrackerComponent);

        public Size Render(IComponent component, RenderWindow window)
        {
            var tracker = (component as IInitiativeTrackerComponent);
            var asset = tracker.Order;
            var maxCollumn = 0;
            SetCursorPosition(window.Initial.X, window.Initial.Y);
            var units = asset.Count();
            var lineLength = 0;
            var lines = 1;
            var currentRow = window.Initial.Y;
            for (int i = 0; i < units; i++)
            {
                var originBackground = ConsoleColor.Black;
                var originColor = ConsoleColor.Gray;
                System.Console.BackgroundColor = originBackground;
                System.Console.ForegroundColor = originColor;
                var element = asset.ElementAt(i);
                var name = $"{element.Unit.Name}({assetStore.ResolveAsset(element.Unit)})";
                lineLength += name.Length;
                if (lineLength > window.Constraints.Width) 
                {
                    SetCursorPosition(0, currentRow + 1);
                    currentRow++;
                    lineLength = 0;
                    lines++;
                }

                if (tracker.ActiveUnit is not null )
                {
                    if (tracker.ActiveUnit == element){
                        System.Console.BackgroundColor = ConsoleColor.Green;
                        System.Console.ForegroundColor = ConsoleColor.Black;
                    }
                    else
                    {
                        System.Console.ForegroundColor = tracker.ActiveUnit.Hero == element.Hero ? ConsoleColor.Green : ConsoleColor.Red;
                    }
                }

                System.Console.Write(name);
                System.Console.BackgroundColor = originBackground;
                System.Console.ForegroundColor = originColor;
                if (i < units - 1)
                {
                    lineLength += 4;
                    if (lineLength > window.Constraints.Width)
                    {
                        SetCursorPosition(0, currentRow + 1);
                        currentRow++;
                        lineLength = 0;
                        lines++;
                    }

                    System.Console.Write(" -> ");
                }
            }

            var origRow = System.Console.CursorTop;
            return new Size(window.Constraints.Width, lines);
        }
    }
}
