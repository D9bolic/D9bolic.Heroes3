using Gaming.Core;
using Heroes.Core.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Heroes.Core
{
    public interface IWindow
    {
        IConductor? Conductor { get; }
    }

    public abstract class Window : IWindow
    {
        private readonly IEventBus _eventBus;

        protected Queue<IConductor> conductors = new Queue<IConductor>();

        public IConductor? Conductor { get; protected set; }

        protected Window(IEventBus eventBus)
        {
            _eventBus = eventBus;
            _eventBus.Subscribe<ConductorOpenedEvent>(OnConductorOpened);
            _eventBus.Subscribe<ConductorClosedEvent>(OnConductorClosed);
            _eventBus.Subscribe<ComponentRenderEvent>(OnComponentRendered);
        }

        protected abstract void OnComponentRendered(ComponentRenderEvent args);

        protected virtual void OnConductorOpened(ConductorOpenedEvent args)
        {
            conductors.Enqueue(args.Conductor);
            Conductor = args.Conductor;
        }

        protected virtual void OnConductorClosed(ConductorClosedEvent args)
        {
            conductors.Dequeue();
        }
    }


    public interface IConductor
    {
        Queue<IComponent> GetRenderQueue();
    }

    public interface IComponent
    {

    }

    public interface IMenu : IComponent
    {

    }
}
