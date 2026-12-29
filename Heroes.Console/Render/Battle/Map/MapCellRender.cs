using Heroes.Battle.BattleMap;
using Heroes.Battle.BattleMap.Mapping.Models;
using Heroes.Battle.Units.Army;
using Heroes.Core.Components;
using Heroes.Core.Components.LogicalTree;
using Heroes.UI.Console.Render.Battle.Map.Mutators;

namespace Heroes.UI.Console.Render.Battle.Map
{
    internal class MapCellRender : IComponentRender
    {
        private readonly IRenderStore renderStore;
        private readonly IMapMutator mutator;

        public MapCellRender(IRenderStore renderStore, IMapMutator mutator)
        {
            this.renderStore = renderStore;
            this.mutator = mutator;
        }

        public Type ApplicableType => typeof(ICellComponent);

        public IRenderedComponent Render(IComponent component, Style style, IEnumerable<IComponentRender> renders)
        {
            var cell = (component as ICellComponent)!;

            var asset = cell.Asset as IAsset ?? new EmptyLanscape();
            var render = renderStore.GetRender(asset, renders);
            var renderedAsset = render.Render(asset, style, renders);
            var console = new VirtualConsole(renderedAsset.Width + 2, renderedAsset.Height + 2, style)
            {
                BackgroundColor = RgbColor.Black,
                ForegroundColor = RgbColor.Gray
            };

            var left = console.Width - 1;
            var top = console.Height - 1;

            console[0, 0] = mutator.RenderBorder(new RenderCell("┌", RgbColor.Black, RgbColor.Gray), cell);
            console[left, 0] = mutator.RenderBorder(new RenderCell("┐", RgbColor.Black, RgbColor.Gray), cell);
            console[0, top] = mutator.RenderBorder(new RenderCell("└", RgbColor.Black, RgbColor.Gray), cell);
            console[left, top] = mutator.RenderBorder(new RenderCell("┘", RgbColor.Black, RgbColor.Gray), cell);
            for (int i = 1; i < left; i++)
            {
                console[i, 0] = mutator.RenderBorder(new RenderCell("─", RgbColor.Black, RgbColor.Gray), cell);
                console[i, top] = mutator.RenderBorder(new RenderCell("─", RgbColor.Black, RgbColor.Gray), cell);

            }

            for (int i = 1; i < top; i++)
            {
                console[0, i] = mutator.RenderBorder(new RenderCell("│", RgbColor.Black, RgbColor.Gray), cell);
                console[left, i] = mutator.RenderBorder(new RenderCell("│", RgbColor.Black, RgbColor.Gray), cell);
            }

            
            mutator.RenderAsset(console, cell, () =>
            {
                console.CopyFromWithoutFormating(1, 1, renderedAsset);
            });
            

            return console;
        }
    }
}
