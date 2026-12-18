using Heroes.Battle.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.MapMutators
{
    internal interface ICellRenderMutator
    {
        public bool IsApplicable(ICell cell);

        void MutateBorder(ICell cell);

        void MutateAsset(ICell cell);
    }
}
