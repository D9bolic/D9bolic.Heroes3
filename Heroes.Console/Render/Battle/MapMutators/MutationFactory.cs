using Heroes.Battle.Mapping.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Heroes.UI.Console.Render.Battle.MapMutators
{
    internal interface IMapMutationFactory
    {

        void RenderBorder(ICell cell, Action render);

        void RenderAsset(ICell cell, Action render);
    }

    internal class MutationFactory : IMapMutationFactory
    {
        private readonly IEnumerable<ICellRenderMutator> mutators;

        public MutationFactory(IEnumerable<ICellRenderMutator> mutators)
        {
            this.mutators = mutators;
        }

        public void RenderAsset(ICell cell, Action render)
        {
            var applicableMutators = mutators.Where(mutator => mutator.IsApplicable(cell));

            var originBackground = ConsoleColor.Black;
            var originColor = ConsoleColor.Gray;
            foreach(var mutator in applicableMutators)
            {
                mutator.MutateAsset(cell);
            }

            render();
            System.Console.BackgroundColor = originBackground;
            System.Console.ForegroundColor = originColor;
        }

        public void RenderBorder(ICell cell, Action render)
        {
            var applicableMutators = mutators.Where(mutator => mutator.IsApplicable(cell));

            var originBackground = ConsoleColor.Black;
            var originColor = ConsoleColor.Gray;
            foreach (var mutator in applicableMutators)
            {
                mutator.MutateBorder(cell);
            }

            render();
            System.Console.BackgroundColor = originBackground;
            System.Console.ForegroundColor = originColor;
        }
    }
}
