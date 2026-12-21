using Heroes.Battle.BattleMap.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.Map.Mutators
{
    internal class AllyMutator : ICellRenderMutator
    {
        public bool IsApplicable(ICell cell)
        {
            return cell.Mutations.Contains(Mutations.Ally);
        }

        public void MutateAsset(ICell cell)
        {
            System.Console.ForegroundColor = ConsoleColor.Green;
        }

        public void MutateBorder(ICell cell)
        {
        }
    }
}
