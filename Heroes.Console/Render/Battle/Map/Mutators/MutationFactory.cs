using Heroes.Battle.BattleMap.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.Map.Mutators
{
    internal interface IMapMutator
    {

        void RenderBorder(IColorEngine engine, ICellComponent cell, Action render);

        void RenderAsset(IColorEngine engine, ICellComponent cell, Action render);
    }

    internal class MutationFactory : IMapMutator
    {
        private readonly IEnumerable<ICellBorderMutator> borderMutators;
        private readonly IEnumerable<ICellAssetMutator> assetMutators;

        public MutationFactory(IEnumerable<ICellBorderMutator> borderMutators, IEnumerable<ICellAssetMutator> assetMutators)
        {
            this.borderMutators = borderMutators;
            this.assetMutators = assetMutators;
        }

        public void RenderAsset(IColorEngine engine, ICellComponent cell, Action render)
        {
            var applicableMutators = assetMutators.Where(mutator => mutator.IsApplicable(cell));

            var originBackground = engine.BackgroundColor;
            var originColor = engine.ForegroundColor;
            foreach(var mutator in applicableMutators)
            {
                mutator.MutateAsset(engine, cell);
            }

            render();
            engine.BackgroundColor = originBackground;
            engine.ForegroundColor = originColor;
        }

        public void RenderBorder(IColorEngine engine, ICellComponent cell, Action render)
        {
            var applicableMutators = borderMutators.Where(mutator => mutator.IsApplicable(cell));

            var originBackground = engine.BackgroundColor;
            var originColor = engine.ForegroundColor;
            foreach (var mutator in applicableMutators)
            {
                mutator.MutateBorder(engine, cell);
            }

            render();
            engine.BackgroundColor = originBackground;
            engine.ForegroundColor = originColor;
        }
    }
}
