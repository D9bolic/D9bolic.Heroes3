using Heroes.Battle.BattleMap.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.Map.Mutators
{
    internal interface ICellRenderMutator
    {
        public bool IsApplicable(ICell cell);
    }

    internal interface ICellBorderMutator : ICellRenderMutator
    {
        void MutateBorder(IColorEngine engine, ICell cell);

    }

    internal interface ICellAssetMutator : ICellRenderMutator
    {
        void MutateAsset(IColorEngine engine, ICell cell);
    }
}
