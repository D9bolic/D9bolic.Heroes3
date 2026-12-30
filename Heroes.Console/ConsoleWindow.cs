using Gaming.Core;
using Heroes.Core;
using Heroes.Core.Components;
using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Events;
using Heroes.Core.Utils;
using Heroes.UI.Console.Render;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace Heroes.UI.Console
{
    internal class ConsoleWindow : Window
    {
        private readonly IRenderEngine engine;
        private readonly Debouncer debouncer = new Debouncer();
        protected ConcurrentDictionary<IGridCell, Debouncer> _debouncers = new();

        public ConsoleWindow(IEventBus eventBus, IRenderEngine renderFactory, Func<EnginesConductor> enginesConductorProvider)
            : base(eventBus, enginesConductorProvider)
        {
            engine = renderFactory;
        }

        protected override void OnComponentRendered(IGridCell args)
        {
            var debouncer = _debouncers.GetOrAdd(args, @ref => new Debouncer());
            debouncer.Debounce(() => engine.RenderComponent(args, _components), 50);
        }

        protected override void OnConductorOpened(ConductorOpenedEvent args)
        {
            base.OnConductorOpened(args);
            CamputeConductor(Conductor);
        }

        protected override void OnConductorClosed(ConductorClosedEvent args)
        {
            base.OnConductorClosed(args);
            CamputeConductor(Conductor);
        }

        private void CamputeConductor(IConductor? conductor)
        {
            if (conductor is null)
            {
                return;
            }

            var componentsTree = conductor.Components;

            var grid = new Grid(new IGridCell?[componentsTree.Rows + 1, componentsTree.Columns]);
            grid[0, 0] = new GridCell(MainMenu, new Style(HorizontalAlligment.Left, VerticalAlligment.Center, CellsSpan.Rows));
            for (int y = 0; y < componentsTree.Rows; y++)
            {
                for (int x = 0; x < componentsTree.Columns; x++)
                {
                    grid[x, y + 1] = componentsTree[x, y];
                }
            }
            _components = grid;
            Draw();
        }

        private IGrid _components;

        private void Draw()
        {
            debouncer.Debounce(() =>
            {
                if (Conductor is null)
                {
                    return;
                }

                engine.Render(_components);
            }, 100);
        }
    }
}
