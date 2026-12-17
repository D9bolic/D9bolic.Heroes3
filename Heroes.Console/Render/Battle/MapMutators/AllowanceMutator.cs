using Heroes.Battle.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.MapMutators
{
    internal class AllowanceMutator : ICellRenderMutator
    {
        public bool IsApplicable(ICell cell)
        {
            return cell.Mutations.Contains(Mutations.Allowed);
        }

        public void RenderAsset(ICell cell, Action render)
        {
            var originBackground = ConsoleColor.Black;
            var originColor = ConsoleColor.Gray;
            System.Console.BackgroundColor = originBackground;
            System.Console.ForegroundColor = cell.Mutations.Contains(Mutations.Enemy) ? ConsoleColor.Red : originColor;
            render();
            System.Console.BackgroundColor = originBackground;
            System.Console.ForegroundColor = originColor;
        }

        public void RenderBorder(ICell cell, Action render)
        {
            var originBackground = ConsoleColor.Black;
            var originColor = ConsoleColor.Gray;
            System.Console.BackgroundColor = originBackground;
            System.Console.ForegroundColor = cell.Mutations.Contains(Mutations.Enemy) ? ConsoleColor.Red : ConsoleColor.Green;
            render();
            System.Console.BackgroundColor = originBackground;
            System.Console.ForegroundColor = originColor;
        }
    }
}
