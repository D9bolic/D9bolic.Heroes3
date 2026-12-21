using Heroes.Battle.BattleMap.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.Map.Mutators
{
    internal class AllowanceMutator : ICellRenderMutator
    {
        public bool IsApplicable(ICell cell)
        {
            return cell.Mutations.Contains(Mutations.Allowed);
        }

        public void MutateAsset(ICell cell)
        {
            var originColor = System.Console.ForegroundColor;
            System.Console.ForegroundColor = cell.Mutations.Contains(Mutations.Enemy) ? ConsoleColor.Red : originColor;
        }

        public void MutateBorder(ICell cell)
        {
            System.Console.ForegroundColor = cell.Mutations.Contains(Mutations.Enemy) ? ConsoleColor.Red : ConsoleColor.Green;
        }
    }
}
