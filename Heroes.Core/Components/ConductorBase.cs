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
    public abstract class ConductorBase : IDisposable
    {
        protected ConcurrentDictionary<IGridCell, Debouncer> _debouncers = new();
        protected Dictionary<IGridCell, PropertyChangedEventHandler> rerenderHandlers = new();

        protected void Init()
        {
            for (int x = 0; x < Components.Columns; x++)
            {
                for (int y = 0; y < Components.Rows; y++)
                {
                    if (Components[x, y] is null)
                    {
                        continue;
                    }

                    var sealedX = x;
                    var sealedY = y;
                    PropertyChangedEventHandler handler = (sender, args) => OnComponentChanged(Components[sealedX, sealedY]!);
                    rerenderHandlers.TryAdd(Components[sealedX, sealedY]!, handler);
                    Components[x, y]!.Component!.PropertyChanged += handler;
                }
            }
        }

        protected void OnComponentChanged(IGridCell component) 
        {
            var debouncer = _debouncers.GetOrAdd(component, @ref => new Debouncer());
            debouncer.Debounce(() => ComponentChanged?.Invoke(component), 50);
        }

        public void Dispose()
        {
            for (int x = 0; x < Components.Columns; x++)
            {
                for (int y = 0; y < Components.Rows; y++)
                {
                    if (Components[x, y] is null)
                    {
                        continue;
                    }

                    var handler = rerenderHandlers[Components[x, y]!];
                    Components[x, y]!.Component!.PropertyChanged -= handler;
                    Components[x, y]!.Component!.Dispose();
                    rerenderHandlers.Remove(Components[x, y]!);
                }
            }
        }

        public IGrid Components { get; protected set; }

        public event ComponentChangedEventHandler ComponentChanged;
    }
}
