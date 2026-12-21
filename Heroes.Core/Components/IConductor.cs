using System.ComponentModel;

namespace Heroes.Core.Components
{
    public interface IConductor
    {
        IGrid GetGrid();

        string InputChannel { get; }
    }
}
