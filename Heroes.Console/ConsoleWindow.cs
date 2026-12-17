using Gaming.Core;
using Heroes.Core;
using Heroes.Core.Events;
using Heroes.UI.Console.Render;
using Heroes.UI.Console.Utils;
using System;
using System.Collections.Generic;
using System.Text;

namespace Heroes.UI.Console
{
    internal class ConsoleWindow : Window
    {
        private readonly IRenderFactory _renderFactory;
        private readonly ISizeStore sizeStore;
        private readonly Debouncer debouncer = new Debouncer();

        public ConsoleWindow(IEventBus eventBus, IRenderFactory renderFactory, ISizeStore sizeStore) : base(eventBus)
        {
            _renderFactory = renderFactory;
            this.sizeStore = sizeStore;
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
                System.Console.Clear();

                System.Console.Write("\x1b[3J");
                System.Console.SetCursorPosition(0, 0);
                sizeStore.Reset();
                if (Conductor is null)
                {
                    return;
                }

                var queue = Conductor.GetRenderQueue();
                while (queue.TryDequeue(out var item))
                {
                    if (item is null)
                    {
                        continue;
                    }

                    _renderFactory.Render(item!);
                }

                System.Console.SetCursorPosition(0, sizeStore.Height);
            }, 100);
        }
    }
}
