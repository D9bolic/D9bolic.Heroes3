using Heroes.Battle.BattleMap.Mapping.Models;

namespace Heroes.Battle.BattleMap.Mapping.Layers
{
    public interface IMapLayer
    {
        IMapLayer? Next { get; set; }

        void Invoke(ICellComponent[,] Map);
    }
} 
