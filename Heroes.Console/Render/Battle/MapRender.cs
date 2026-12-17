using Heroes.Battle;
using Heroes.Battle.Mapping;
using Heroes.Core;
using Heroes.UI.Console.Render.Assets;
using Heroes.UI.Console.Render.Battle.MapMutators;
using static System.Net.Mime.MediaTypeNames;

namespace Heroes.UI.Console.Render.Battle
{
    internal class MapRender : ConsoleRenderBase, IRender
    {
        private readonly ISizeStore sizeStore;
        private readonly IAssetStore assetStore;

        private readonly IEnumerable<ICellRenderMutator> mutators;

        public MapRender(ISizeStore sizeStore, IAssetStore assetStore, IEnumerable<ICellRenderMutator> mutators)
        {
            this.sizeStore = sizeStore;
            this.assetStore = assetStore;
            this.mutators = mutators;
        }

        public Type ApplicableType => typeof(IMapComponent);

        public void Render(IComponent component)
        {
            var map = (component as IMapComponent).Map;

            SetCursorPosition(sizeStore.Width, 0);
            var origRow = 0;
            var origCol = sizeStore.Width;

            for (var y = 0; y < MapConstants.MapRows; y++)
            {
                for (var x = 0; x < MapConstants.MapCollumns; x++)
                {
                    var cell = map[x, y];
                    var mutator = mutators.First(mutator => mutator.IsApplicable(cell));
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

            origRow = System.Console.CursorTop;
            origCol = System.Console.CursorLeft;
            SetCursorPosition(origCol + 3, 0);
            sizeStore.Width += MapConstants.MapCollumns * 3;
            sizeStore.Height = Math.Max(sizeStore.Height, MapConstants.MapRows * 3);
        }
    }
}
