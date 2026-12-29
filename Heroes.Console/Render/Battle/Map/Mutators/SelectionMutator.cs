using Heroes.Battle.BattleMap.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.Map.Mutators
{
    internal class SelectionMutator : ICellBorderMutator
    {
        public bool IsApplicable(ICellComponent cell)
        {
            return cell.Mutations.Contains(Mutations.Selected);
        }

        public void MutateBorder(IColorEngine engine, ICellComponent cell)
        {
            if (cell.Mutations.Contains(Mutations.Allowed))
            {
                engine.BackgroundColor = cell.Mutations.Contains(Mutations.Enemy) ? RgbColor.Red : RgbColor.Green;
            }
            else
            {
                engine.BackgroundColor = RgbColor.DarkGray;
            }

        }
    }
}
