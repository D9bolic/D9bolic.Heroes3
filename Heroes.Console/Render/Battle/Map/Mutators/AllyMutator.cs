using Heroes.Battle.BattleMap.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.Map.Mutators
{
    internal class AllyMutator : ICellAssetMutator
    {
        public bool IsApplicable(ICell cell)
        {
            return cell.Mutations.Contains(Mutations.Ally);
        }

        public void MutateAsset(IColorEngine engine, ICell cell)
        {
            engine.ForegroundColor = ConsoleColor.Green;
        }
    }
}
