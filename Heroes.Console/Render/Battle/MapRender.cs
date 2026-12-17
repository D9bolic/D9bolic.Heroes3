using Heroes.Battle;
using Heroes.Battle.Mapping;
using Heroes.Battle.Mapping.Models;
using Heroes.Core;
using Heroes.UI.Console.Render.Assets;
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
                    var mutator = mutators.First(mutator => mutator.IsApplicable(map[x, y]));
                    var originBackground = ConsoleColor.Black;
                    var originColor = ConsoleColor.Gray;
                    System.Console.BackgroundColor = originBackground;
                    System.Console.ForegroundColor = originColor;
                    var cellRow = System.Console.CursorTop;
                    var cellColl = System.Console.CursorLeft;

                    mutator.RenderBorder(()=> System.Console.Write("┌─┐"));

                    SetCursorPosition(cellColl, cellRow + 1);
                    mutator.RenderBorder(() => System.Console.Write("│"));

                    mutator.RenderAsset(() =>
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

                    mutator.RenderBorder(() => System.Console.Write($"│"));

                    SetCursorPosition(cellColl, cellRow + 2);
                    mutator.RenderBorder(() => System.Console.Write("└─┘"));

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

    internal interface ICellRenderMutator
    {
        public bool IsApplicable(ICell cell);

        void RenderBorder(Action render);

        void RenderAsset(Action render);
    }

    internal class ActiveUnitMutator : ICellRenderMutator
    {
        public bool IsApplicable(ICell cell)
        {
            return cell.Mutations.Any(x => x == Mutations.Ally) &&
                   cell.Mutations.Any(x => x == Mutations.Selected);
        }

        public void RenderAsset(Action render)
        {
            var originBackground = ConsoleColor.Black;
            var originColor = ConsoleColor.Gray;
            System.Console.BackgroundColor = ConsoleColor.Green;
            System.Console.ForegroundColor = ConsoleColor.Black;
            render();
            System.Console.BackgroundColor = originBackground;
            System.Console.ForegroundColor = originColor;
        }

        public void RenderBorder(Action render)
        {
            render();
        }
    }

    internal class AllyMutator : ICellRenderMutator
    {
        public bool IsApplicable(ICell cell)
        {
            return cell.Mutations.Any(x => x == Mutations.Ally);
        }

        public void RenderAsset(Action render)
        {
            var originBackground = ConsoleColor.Black;
            var originColor = ConsoleColor.Gray;
            System.Console.ForegroundColor = ConsoleColor.Green;
            render();
            System.Console.BackgroundColor = originBackground;
            System.Console.ForegroundColor = originColor;
        }

        public void RenderBorder(Action render)
        {
            render();
        }
    }

    internal class EnemyMutator : ICellRenderMutator
    {
        public bool IsApplicable(ICell cell)
        {
            return cell.Mutations.Any(x => x == Mutations.Enemy);
        }

        public void RenderAsset(Action render)
        {
            var originBackground = ConsoleColor.Black;
            var originColor = ConsoleColor.Gray;
            System.Console.ForegroundColor = ConsoleColor.Red;
            render();
            System.Console.BackgroundColor = originBackground;
            System.Console.ForegroundColor = originColor;
        }

        public void RenderBorder(Action render)
        {
            render();
        }
    }

    internal class DefaultMutator : ICellRenderMutator
    {
        public bool IsApplicable(ICell cell)
        {
            return true;
        }

        public void RenderAsset(Action render)
        {
            render();
        }

        public void RenderBorder(Action render)
        {
            render();
        }
    }
}
