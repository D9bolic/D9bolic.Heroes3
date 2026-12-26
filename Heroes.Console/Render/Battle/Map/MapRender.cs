using Heroes.Battle.BattleMap;
using Heroes.Battle.BattleMap.Mapping;
using Heroes.Core.Components.LogicalTree;
using Heroes.UI.Console.Render.Assets;
using Heroes.UI.Console.Render.Battle.Map.Mutators;

namespace Heroes.UI.Console.Render.Battle.Map
{
    internal class MapRender : IComponentRender
    {
        private readonly IAssetStore assetStore;
        private readonly IMapMutator mutator;

        public MapRender(IAssetStore assetStore, IMapMutator mutator)
        {
            this.assetStore = assetStore;
            this.mutator = mutator;
        }

        public Type ApplicableType => typeof(IMapComponent);

        public IRenderedComponent Render(IGridCell component)
        {
            var render = (component.Component as IMapComponent)!;
            var map = render.Map;

            var console = new VirtualConsole
            {
                HorizontalAlligment = component.HorizontalAlligment,
                VerticalAlligment = component.VerticalAlligment,
                Span = component.Span,
            };
            var origRow = 0;
            var origCol = 0;

            for (var y = 0; y < render.Rows; y++)
            {
                for (var x = 0; x < render.Collumns; x++)
                {
                    var cell = map[x, y];
                    var originBackground = ConsoleColor.Black;
                    var originColor = ConsoleColor.Gray;
                    console.BackgroundColor = originBackground;
                    console.ForegroundColor = originColor;
                    var cellRow = console.CursorTop;
                    var cellColl = console.CursorLeft;

                    mutator.RenderBorder(console, cell, ()=> console.Write("┌─┐"));

                    console.SetCursorPosition(cellColl, cellRow + 1);
                    mutator.RenderBorder(console, cell, () => console.Write("│"));

                    mutator.RenderAsset(console, cell, () =>
                    {
                        if (map[x, y].Asset is not null)
                        {
                            console.Write(assetStore.ResolveAsset(map[x, y].Asset!));
                        }
                        else
                        {
                            console.Write($" ");
                        }
                    });

                    mutator.RenderBorder(console, cell, () => console.Write($"│"));

                    console.SetCursorPosition(cellColl, cellRow + 2);
                    mutator.RenderBorder(console, cell, () => console.Write("└─┘"));

                    console.SetCursorPosition(cellColl + 3, cellRow);
                }

                var lineRow = console.CursorTop;

                console.SetCursorPosition(origCol, lineRow + 3);
            }

            return console;
        }
    }
}
