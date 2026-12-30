using Gaming.Core;
using Heroes.Core.Components;
using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Components.Menues;
using Heroes.Core.Events;
using System.Collections.Concurrent;

namespace Heroes.Core
{
    public interface IWindow
    {
        IConductor? Conductor { get; }

        public IMenu MainMenu { get; }
    }

    public abstract class Window : IWindow, IDisposable
    {
        private readonly IEventBus _eventBus;

        protected ConcurrentStack<IConductor> conductors = new ConcurrentStack<IConductor>();

        public IConductor? Conductor { get; protected set; }

        public IMenu MainMenu { get; protected set; }

        protected Window(IEventBus eventBus, Func<EnginesConductor> enginesConductorProvider)
        {
            _eventBus = eventBus;
            MainMenu = new Menu(new IMenuItem[]
            {
                new ExitMainMenuItem(eventBus),
                new EnginesMenuItem(eventBus, enginesConductorProvider)
            }, RenderDirection.Horizontal);
            _eventBus.Subscribe<ConductorOpenedEvent>(OnConductorOpened);
            _eventBus.Subscribe<ConductorClosedEvent>(OnConductorClosed);
            _eventBus.Subscribe<ConductorSubstitutionEvent>(OnConductorSubstituted);
        }

        protected abstract void OnComponentRendered(IGridCell args);

        protected virtual void OnConductorOpened(ConductorOpenedEvent args)
        {
            if (Conductor is not null && Conductor.GetType() == args.Conductor.GetType())
            {
                return;
            }

            conductors.Push(args.Conductor);
            Conductor = args.Conductor;
            Conductor.ComponentChanged += OnComponentRendered;
        }

        protected virtual void OnConductorClosed(ConductorClosedEvent args)
        {
            if (!conductors.TryPop(out var previous))
            {
                return;
            }

            previous.ComponentChanged -= OnComponentRendered;
            previous.Dispose();
            if (conductors.TryPeek(out var current))
            {
                Conductor = current;
            }
            else
            {
                Conductor = null;
            }
        }

        protected virtual void OnConductorSubstituted(ConductorSubstitutionEvent args)
        {
            if (Conductor is not null && Conductor.GetType() == args.Conductor.GetType())
            {
                return;
            }

            if (conductors.TryPop(out var previous))
            {
                previous.ComponentChanged -= OnComponentRendered;
                previous.Dispose();
            }

            conductors.Push(args.Conductor);
            Conductor = args.Conductor;
            Conductor.ComponentChanged += OnComponentRendered;
        }


        public void Dispose()
        {
            _eventBus.UnSubscribe<ConductorOpenedEvent>(OnConductorOpened);
            _eventBus.UnSubscribe<ConductorClosedEvent>(OnConductorClosed);
            _eventBus.UnSubscribe<ConductorSubstitutionEvent>(OnConductorSubstituted);
        }
    }
}
