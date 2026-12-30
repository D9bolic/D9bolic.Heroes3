using Heroes.Battle.BattleMap.Mapping.Models;

namespace Heroes.UI.Console.Render.Battle.Map.Mutators
{
    internal interface IMapCellMutator
    {
        void MutateAsset(IRenderedComponent engine, ICellComponent cell);

        IRenderCell MutateBorder(IRenderCell engine, ICellComponent cell);
    }

    internal class MapCellMutator : IMapCellMutator
    {
        private readonly IEnumerable<ICellBorderMutator> borderMutators;
        private readonly IEnumerable<ICellAssetMutator> assetMutators;

        public MapCellMutator(IEnumerable<ICellBorderMutator> borderMutators, IEnumerable<ICellAssetMutator> assetMutators)
        {
            this.borderMutators = borderMutators;
            this.assetMutators = assetMutators;
        }

        public void MutateAsset(IRenderedComponent engine, ICellComponent cell)
        {
            var applicableMutators = assetMutators.Where(mutator => mutator.IsApplicable(cell));

            for (int x = 0; x < engine.Width; x++)
            {
                for (int y = 0; y < engine.Height; y++)
                {
                    foreach (var mutator in applicableMutators)
                    {
                        mutator.MutateAsset(engine[x, y], cell);
                    }
                }
            }
        }

        public IRenderCell MutateBorder(IRenderCell engine, ICellComponent cell)
        {
            var applicableMutators = borderMutators.Where(mutator => mutator.IsApplicable(cell));

            var originBackground = engine.BackgroundColor;
            var originColor = engine.ForegroundColor;
            foreach (var mutator in applicableMutators)
            {
                mutator.MutateBorder(engine, cell);
            }

            return engine;
        }
    }
}
