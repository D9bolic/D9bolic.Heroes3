using Heroes.Battle.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.MapMutators
{
    internal interface ICellRenderMutator
    {
        public bool IsApplicable(ICell cell);

        void RenderBorder(ICell cell, Action render);

        void RenderAsset(ICell cell, Action render);
    }
}
