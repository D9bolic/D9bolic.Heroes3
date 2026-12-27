using Gaming.Core;
using Heroes.Core.Components;
using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Events;
using Heroes.Core.Logic;
using Heroes.Core.Utils;
using System.Collections.Concurrent;
using System.ComponentModel;

namespace Heroes.Battle.BattleMap
{
    public abstract class ConductorBase
    {
        protected ConcurrentDictionary<IGridCell, Debouncer> _debouncers = new();

        protected void OnComponentChanged(IGridCell component) 
        {
            var debouncer = _debouncers.GetOrAdd(component, @ref => new Debouncer());
            debouncer.Debounce(() => ComponentChanged?.Invoke(component), 50);
        }

        public event ComponentChangedEventHandler ComponentChanged;
    }
}
