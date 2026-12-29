using Heroes.Core.Components.LogicalTree;
using System.ComponentModel;

namespace Heroes.Core.Components
{
    public interface IConductor : IDisposable
    {
        IGrid Components { get; }

        string InputChannel { get; }

        event ComponentChangedEventHandler ComponentChanged;
    }


    /// event raised when a property is changed on a component.
    /// </summary>
    public delegate void ComponentChangedEventHandler(IGridCell component);
}
