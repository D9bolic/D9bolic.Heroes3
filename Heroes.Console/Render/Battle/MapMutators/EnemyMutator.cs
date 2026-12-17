using Heroes.Battle.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.MapMutators
{
    internal class EnemyMutator : ICellRenderMutator
    {
        public bool IsApplicable(ICell cell)
        {
            return cell.Mutations.Contains(Mutations.Enemy);
        }

        public void RenderAsset(ICell cell, Action render)
        {
            var originBackground = ConsoleColor.Black;
            var originColor = ConsoleColor.Gray;
            System.Console.ForegroundColor = ConsoleColor.Red;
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
