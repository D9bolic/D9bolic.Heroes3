using Heroes.Battle.BattleMap.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.Map.Mutators
{
    internal class ActiveUnitMutator : ICellAssetMutator
    {
        public bool IsApplicable(ICellComponent cell)
        {
            return cell.Mutations.Contains(Mutations.Active);
        }

        public void MutateAsset(IColorEngine engine, ICellComponent cell)
        {
            engine.BackgroundColor = RgbColor.Green;
            engine.ForegroundColor = RgbColor.Black;
        }
    }
}
