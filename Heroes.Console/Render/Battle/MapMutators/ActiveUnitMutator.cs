using Heroes.Battle.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.MapMutators
{
    internal class ActiveUnitMutator : ICellRenderMutator
    {
        public bool IsApplicable(ICell cell)
        {
            return cell.Mutations.Contains(Mutations.Ally) &&
                   cell.Mutations.Contains(Mutations.Selected);
        }

        public void RenderAsset(ICell cell, Action render)
        {
            var originBackground = ConsoleColor.Black;
            var originColor = ConsoleColor.Gray;
            System.Console.BackgroundColor = ConsoleColor.Green;
            System.Console.ForegroundColor = ConsoleColor.Black;
            render();
            System.Console.BackgroundColor = originBackground;
            System.Console.ForegroundColor = originColor;
        }

        public void RenderBorder(ICell cell, Action render)
        {
            render();
        }
    }
}
