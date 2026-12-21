using Heroes.Battle.BattleMap;
using Heroes.Battle.BattleMap.Mapping;
using Heroes.Core.Components;
using Heroes.UI.Console.Render.Assets;
using Heroes.UI.Console.Render.Battle.Map.Mutators;

namespace Heroes.UI.Console.Render.Battle.Map
{
    internal class MapRender : ConsoleRenderBase, IRender
    {
        private readonly IAssetStore assetStore;
        private readonly IMapMutationFactory mutator;

        public MapRender(IAssetStore assetStore, IMapMutationFactory mutator)
        {
            this.assetStore = assetStore;
            this.mutator = mutator;
        }

        public Type ApplicableType => typeof(IMapComponent);

        public Size Render(IComponent component, RenderWindow window)
        {
            var map = (component as IMapComponent).Map;

            SetCursorPosition(window.Initial.X, window.Initial.Y);
            var origRow = 0;
            var origCol = window.Initial.X;

            for (var y = 0; y < MapConstants.MapRows; y++)
            {
                for (var x = 0; x < MapConstants.MapCollumns; x++)
                {
                    var cell = map[x, y];
                    var originBackground = ConsoleColor.Black;
                    var originColor = ConsoleColor.Gray;
                    System.Console.BackgroundColor = originBackground;
                    System.Console.ForegroundColor = originColor;
                    var cellRow = System.Console.CursorTop;
                    var cellColl = System.Console.CursorLeft;

                    mutator.RenderBorder(cell, ()=> System.Console.Write("┌─┐"));

                    SetCursorPosition(cellColl, cellRow + 1);
                    mutator.RenderBorder(cell, () => System.Console.Write("│"));

                    mutator.RenderAsset(cell, () =>
                    {
                        if (map[x, y].Asset is not null)
                        {
                            System.Console.Write(assetStore.ResolveAsset(map[x, y].Asset!));
                        }
                        else
                        {
                            System.Console.Write($" ");
                        }
                    });

                    mutator.RenderBorder(cell, () => System.Console.Write($"│"));

                    SetCursorPosition(cellColl, cellRow + 2);
                    mutator.RenderBorder(cell, () => System.Console.Write("└─┘"));

                    SetCursorPosition(cellColl + 3, cellRow);
                }

                var lineRow = System.Console.CursorTop;

                SetCursorPosition(origCol, lineRow + 3);
            }

            return new Size(MapConstants.MapCollumns * 3, MapConstants.MapRows * 3);
        }
    }
}
