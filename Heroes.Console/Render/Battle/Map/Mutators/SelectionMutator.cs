using Heroes.Battle.BattleMap.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.Map.Mutators
{
    internal class SelectionMutator : ICellRenderMutator
    {
        public bool IsApplicable(ICell cell)
        {
            return cell.Mutations.Contains(Mutations.Selected);
        }

        public void MutateAsset(ICell cell)
        {
        }

        public void MutateBorder(ICell cell)
        {
            if (cell.Mutations.Contains(Mutations.Allowed))
            {
                System.Console.BackgroundColor = cell.Mutations.Contains(Mutations.Enemy) ? ConsoleColor.Red : ConsoleColor.Green;
            }
            else
            {
                System.Console.BackgroundColor = ConsoleColor.DarkGray;
            }

        }
    }
}
