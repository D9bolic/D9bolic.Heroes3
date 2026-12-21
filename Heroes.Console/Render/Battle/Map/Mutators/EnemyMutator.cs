using Heroes.Battle.BattleMap.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.Map.Mutators
{
    internal class EnemyMutator : ICellRenderMutator
    {
        public bool IsApplicable(ICell cell)
        {
            return cell.Mutations.Contains(Mutations.Enemy);
        }

        public void MutateAsset(ICell cell)
        {
            System.Console.ForegroundColor = ConsoleColor.Red;
        }

        public void MutateBorder(ICell cell)
        {
        }
    }
}
