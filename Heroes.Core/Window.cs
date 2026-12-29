using Gaming.Core;
using Heroes.Core.Components;
using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Components.Menues;
using Heroes.Core.Events;

namespace Heroes.Core
{
    public interface IWindow
    {
        IConductor? Conductor { get; }

        public IMenu MainMenu { get; }
    }

    public abstract class Window : IWindow
    {
        private readonly IEventBus _eventBus;

        protected Queue<IConductor> conductors = new Queue<IConductor>();

        public IConductor? Conductor { get; protected set; }

        public IMenu MainMenu { get; protected set; }

        protected Window(IEventBus eventBus)
        {
            _eventBus = eventBus;
            MainMenu = new Menu(new IMenuItem[]
            {
                new ExitMainMenuItem(eventBus)
            }, RenderDirection.Horizontal);
            _eventBus.Subscribe<ConductorOpenedEvent>(OnConductorOpened);
            _eventBus.Subscribe<ConductorClosedEvent>(OnConductorClosed);
        }

        protected abstract void OnComponentRendered(IGridCell args);

        protected virtual void OnConductorOpened(ConductorOpenedEvent args)
        {
            conductors.Enqueue(args.Conductor);
            Conductor = args.Conductor;
            Conductor.ComponentChanged += OnComponentRendered;
        }

        protected virtual void OnConductorClosed(ConductorClosedEvent args)
        {
            var previous = conductors.Dequeue();
            previous.ComponentChanged -= OnComponentRendered;
            previous.Dispose();
        }
    }
}
