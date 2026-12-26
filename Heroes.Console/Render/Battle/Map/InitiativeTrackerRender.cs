using Heroes.Battle.BattleMap;
using Heroes.Core.Components.LogicalTree;
using Heroes.UI.Console.Render.Assets;

namespace Heroes.UI.Console.Render.Battle.Map
{
    internal class InitiativeTrackerRender : IComponentRender
    {
        private readonly IAssetStore assetStore;

        public InitiativeTrackerRender(IAssetStore assetStore)
        {
            this.assetStore = assetStore;
        }

        public Type ApplicableType => typeof(IInitiativeTrackerComponent);

        public IRenderedComponent Render(IGridCell component)
        {
            var tracker = (component.Component as IInitiativeTrackerComponent);
            var asset = tracker.Order;
            var console = new VirtualConsole
            {
                HorizontalAlligment = component.HorizontalAlligment,
                VerticalAlligment = component.VerticalAlligment,
                Span = component.Span,
            };
            var maxCollumn = 0;
            var units = asset.Count();
            var lineLength = 0;
            var lines = 1;
            var currentRow = 0;
            for (int i = 0; i < units; i++)
            {
                var originBackground = ConsoleColor.Black;
                var originColor = ConsoleColor.Gray;
                console.BackgroundColor = originBackground;
                console.ForegroundColor = originColor;
                var element = asset.ElementAt(i);
                var name = $"{element.Unit.Name}({assetStore.ResolveAsset(element.Unit)})";
                lineLength += name.Length;

                if (tracker.ActiveUnit is not null )
                {
                    if (tracker.ActiveUnit == element){
                        console.BackgroundColor = ConsoleColor.Green;
                        console.ForegroundColor = ConsoleColor.Black;
                    }
                    else
                    {
                        console.ForegroundColor = tracker.ActiveUnit.Hero == element.Hero ? ConsoleColor.Green : ConsoleColor.Red;
                    }
                }

                console.Write(name);
                console.BackgroundColor = originBackground;
                console.ForegroundColor = originColor;
                if (i < units - 1)
                {
                    lineLength += 4;

                    console.Write(" -> ");
                }
            }

            return console;
        }
    }
}
