using Heroes.Battle.BattleMap.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.Map.Mutators
{
    internal interface ICellRenderMutator
    {
        public bool IsApplicable(ICell cell);

        void MutateBorder(ICell cell);

        void MutateAsset(ICell cell);
    }
}
