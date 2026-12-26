using Heroes.Core.Components.LogicalTree;
using System.ComponentModel;

namespace Heroes.Core.Components
{
    public interface IConductor
    {
        IGrid Components { get; }

        string InputChannel { get; }
    }
}
