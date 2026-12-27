using Gaming.Core;
using Heroes.Core;
using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Components.Menues;
using Heroes.Core.Events;
using Heroes.Core.Utils;
using Heroes.UI.Console.Render;
using Heroes.UI.Console.Render.Common;
using System.Collections.Concurrent;
using System.ComponentModel;

namespace Heroes.UI.Console
{
    internal class ConsoleWindow : Window
    {
        private readonly IRenderEngine engine;
        private readonly IConsoleMenuDispatcher menuDispatcher;
        private readonly Debouncer debouncer = new Debouncer();
        protected ConcurrentDictionary<IGridCell, Debouncer> _debouncers = new();

        public ConsoleWindow(IEventBus eventBus, IMainMenu mainMenu, IRenderEngine renderFactory, IConsoleMenuDispatcher menuDispatcher) : base(eventBus, mainMenu)
        {
            engine = renderFactory;
            this.menuDispatcher = menuDispatcher;
        }

        protected override void OnComponentRendered(IGridCell args)
        {
            var debouncer = _debouncers.GetOrAdd(args, @ref => new Debouncer());
            debouncer.Debounce(() => engine.RenderComponent(args, _components), 50);
        }

        protected override void OnConductorOpened(ConductorOpenedEvent args)
        {
            var componentsTree = args.Conductor.Components;

            var grid = new Grid(new IGridCell?[componentsTree.Rows + 1, componentsTree.Columns]);
            grid[0, 0] = new GridCell(MainMenu, HorizontalAlligment.Left, VerticalAlligment.Center, CellsSpan.Rows);
            for (int y = 0; y < componentsTree.Rows; y++)
            {
                for (int x = 0; x < componentsTree.Columns; x++)
                {
                    grid[x, y + 1] = componentsTree[x, y];
                }
            }
            _components = grid;

            base.OnConductorOpened(args);
            Draw();
        }

        protected override void OnConductorClosed(ConductorClosedEvent args)
        {
            base.OnConductorClosed(args);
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

                menuDispatcher.Reset();
                engine.Render(_components);
            }, 100);
        }

        public override bool Equals(object? obj)
        {
            return obj is ConsoleWindow window &&
                   EqualityComparer<IConsoleMenuDispatcher>.Default.Equals(menuDispatcher, window.menuDispatcher);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(menuDispatcher);
        }
    }
}
