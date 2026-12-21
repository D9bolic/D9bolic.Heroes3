using Gaming.Core;
using Heroes.Core;
using Heroes.Core.Events;
using Heroes.UI.Console.Render;
using Heroes.UI.Console.Utils;

namespace Heroes.UI.Console
{
    internal class ConsoleWindow : Window
    {
        private readonly IRenderFactory _renderFactory;
        private readonly Debouncer debouncer = new Debouncer();

        public ConsoleWindow(IEventBus eventBus, IRenderFactory renderFactory) : base(eventBus)
        {
            _renderFactory = renderFactory;
        }

        protected override void OnComponentRendered(ComponentRenderEvent args)
        {
            Draw();
        }

        protected override void OnConductorOpened(ConductorOpenedEvent args)
        {
            base.OnConductorOpened(args);
            Draw();
        }

        protected override void OnConductorClosed(ConductorClosedEvent args)
        {
            base.OnConductorClosed(args);
            Draw();
        }

        private void Draw()
        {
            debouncer.Debounce(() =>
            {
                if (Conductor is null)
                {
                    return;
                }

                var grid = Conductor.GetGrid();
                _renderFactory.Render(grid);
            }, 100);
        }
    }
}
