using Heroes.Battle.BattleMap.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.Map.Mutators
{
    internal class AllowanceMutator : ICellBorderMutator, ICellAssetMutator
    {
        public bool IsApplicable(ICellComponent cell)
        {
            return cell.Mutations.Contains(Mutations.Allowed);
        }

        public void MutateAsset(IColorEngine engine, ICellComponent cell)
        {
            var originColor = engine.ForegroundColor;
            engine.ForegroundColor = cell.Mutations.Contains(Mutations.Enemy) ? RgbColor.Red : originColor;
        }

        public void MutateBorder(IColorEngine engine, ICellComponent cell)
        {
            engine.ForegroundColor = cell.Mutations.Contains(Mutations.Enemy) ? RgbColor.Red : RgbColor.Green;
        }
    }
}
