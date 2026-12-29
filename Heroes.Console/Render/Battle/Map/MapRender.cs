using Heroes.Battle.BattleMap;
using Heroes.Core.Components;
using Heroes.Core.Components.LogicalTree;
using Heroes.UI.Console.Render.Assets;
using Heroes.UI.Console.Render.Battle.Map.Mutators;

namespace Heroes.UI.Console.Render.Battle.Map
{
    internal class MapRender : IComponentRender
    {
        private readonly IRenderStore renderStore;

        public MapRender(IRenderStore renderStore)
        {
            this.renderStore = renderStore;
        }

        public Type ApplicableType => typeof(IMapComponent);

        public IRenderedComponent Render(IComponent component, Style style, IEnumerable<IComponentRender> renders)
        {
            var renderedMap = (component as IMapComponent)!;
            var map = renderedMap.Map;

            var console = new VirtualConsole(style);

            for (var y = 0; y < renderedMap.Rows; y++)
            {
                var cellColl = 0;
                var cellRow = console.Height;
                for (var x = 0; x < renderedMap.Collumns; x++)
                {
                    var cell = map[x, y];
                    var renderedCell = renderStore.GetRender(cell, renders).Render(cell, style, renders);
                    cellColl += renderedCell.Width;
                    console.CopyFrom(cellColl, cellRow, renderedCell);
                }
            }

            return console;
        }
    }
}
