using Heroes.Battle.BattleMap;
using Heroes.Battle.BattleMap.Mapping.Models;
using Heroes.Core.Components;
using Heroes.Core.Components.LogicalTree;
using Heroes.UI.Console.Render.Assets;
using Heroes.UI.Console.Render.Battle.Map.Mutators;

namespace Heroes.UI.Console.Render.Battle.Map
{
    internal class MapCellRender : IComponentRender
    {
        private readonly IAssetStore assetStore;
        private readonly IMapMutator mutator;

        public MapCellRender(IAssetStore assetStore, IMapMutator mutator)
        {
            this.assetStore = assetStore;
            this.mutator = mutator;
        }

        public Type ApplicableType => typeof(ICellComponent);

        public IRenderedComponent Render(IComponent component, Style style, IEnumerable<IComponentRender> renders)
        {
            var cell = (component as ICellComponent)!;

            var console = new VirtualConsole(style);
            var origRow = 0;
            var origCol = 0;
            var originBackground = RgbColor.Black;
            var originColor = RgbColor.Gray;
            console.BackgroundColor = originBackground;
            console.ForegroundColor = originColor;
            var cellRow = console.CursorTop;
            var cellColl = console.CursorLeft;

            mutator.RenderBorder(console, cell, () => console.Write("┌─┐"));

            console.SetCursorPosition(cellColl, cellRow + 1);
            mutator.RenderBorder(console, cell, () => console.Write("│"));

            mutator.RenderAsset(console, cell, () =>
            {
                if (cell.Asset is not null)
                {
                    console.Write(assetStore.ResolveAsset(cell.Asset!));
                }
                else
                {
                    console.Write($" ");
                }
            });

            mutator.RenderBorder(console, cell, () => console.Write($"│"));

            console.SetCursorPosition(cellColl, cellRow + 2);
            mutator.RenderBorder(console, cell, () => console.Write("└─┘"));

            return console;
        }
    }
}
