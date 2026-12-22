using Heroes.Battle.BattleMap.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.Map.Mutators
{
    internal class AllowanceMutator : ICellBorderMutator, ICellAssetMutator
    {
        public bool IsApplicable(ICell cell)
        {
            return cell.Mutations.Contains(Mutations.Allowed);
        }

        public void MutateAsset(IColorEngine engine, ICell cell)
        {
            var originColor = engine.ForegroundColor;
            engine.ForegroundColor = cell.Mutations.Contains(Mutations.Enemy) ? ConsoleColor.Red : originColor;
        }

        public void MutateBorder(IColorEngine engine, ICell cell)
        {
            engine.ForegroundColor = cell.Mutations.Contains(Mutations.Enemy) ? ConsoleColor.Red : ConsoleColor.Green;
        }
    }
}
