using Heroes.Battle.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.MapMutators
{
    internal class DefaultMutator : ICellRenderMutator
    {
        public bool IsApplicable(ICell cell)
        {
            return true;
        }

        public void RenderAsset(ICell cell, Action render)
        {
            render();
        }

        public void RenderBorder(ICell cell, Action render)
        {
            render();
        }
    }
}
