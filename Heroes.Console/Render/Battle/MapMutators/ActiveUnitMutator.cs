using Heroes.Battle.Logic.Stores;
using Heroes.Battle.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.MapMutators
{
    internal class ActiveUnitMutator : ICellRenderMutator
    {
        public bool IsApplicable(ICell cell)
        {
            return cell.Mutations.Contains(Mutations.Active);
        }

        public void MutateAsset(ICell cell)
        {
            System.Console.BackgroundColor = ConsoleColor.Green;
            System.Console.ForegroundColor = ConsoleColor.Black;
        }

        public void MutateBorder(ICell cell)
        {
        }
    }
}
