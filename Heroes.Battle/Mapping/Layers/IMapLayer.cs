using Heroes.Battle.Mapping.Models;

namespace Heroes.Battle.Mapping.Layers
{
    public interface IMapLayer
    {
        IMapLayer? Next { get; set; }

        void Invoke(ICell[,] Map);
    }
} 
