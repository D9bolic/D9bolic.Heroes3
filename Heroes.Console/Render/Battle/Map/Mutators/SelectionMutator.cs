using Heroes.Battle.BattleMap.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.Map.Mutators
{
    internal class SelectionMutator : ICellBorderMutator
    {
        public bool IsApplicable(ICell cell)
        {
            return cell.Mutations.Contains(Mutations.Selected);
        }

        public void MutateBorder(IColorEngine engine, ICell cell)
        {
            if (cell.Mutations.Contains(Mutations.Allowed))
            {
                engine.BackgroundColor = cell.Mutations.Contains(Mutations.Enemy) ? ConsoleColor.Red : ConsoleColor.Green;
            }
            else
            {
                engine.BackgroundColor = ConsoleColor.DarkGray;
            }

        }
    }
}
