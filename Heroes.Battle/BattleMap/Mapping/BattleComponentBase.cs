using Gaming.Core;
using Heroes.Core.Components;
using Heroes.Core.Events;
using Heroes.Core.Utils;

namespace Heroes.Battle.BattleMap.Mapping
{
    public abstract class BattleComponentBase : IComponent
    {
        protected IEventBus _eventBus;
        protected Debouncer Debouncer = new Debouncer();

        protected BattleComponentBase(IEventBus eventBus)
        {
            _eventBus = eventBus;
        }

        protected void Rerender(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            Debouncer.Debounce(() =>
            {
                _eventBus.Publish(new ComponentRenderEvent
                {
                    Component = this
                });
            }, 100);
        }
    }
}
