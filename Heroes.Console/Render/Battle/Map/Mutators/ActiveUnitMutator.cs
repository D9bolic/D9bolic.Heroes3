using Heroes.Battle.BattleMap.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.Map.Mutators
{
    internal class ActiveUnitMutator : ICellAssetMutator
    {
        public bool IsApplicable(ICell cell)
        {
            return cell.Mutations.Contains(Mutations.Active);
        }

        public void MutateAsset(IColorEngine engine, ICell cell)
        {
            engine.BackgroundColor = ConsoleColor.Green;
            engine.ForegroundColor = ConsoleColor.Black;
        }
    }
}
