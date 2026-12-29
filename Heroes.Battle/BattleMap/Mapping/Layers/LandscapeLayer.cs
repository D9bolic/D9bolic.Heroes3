using Heroes.Battle.BattleMap.Logic.Stores;
using Heroes.Battle.BattleMap.Mapping.Models;

namespace Heroes.Battle.BattleMap.Mapping.Layers
{
    public class LandscapeLayer : IMapLayer
    {
        public IMapLayer? Next { get; set; }

        private readonly IMapStore mapStore;

        public LandscapeLayer(IMapStore mapStore
            )
        {
            this.mapStore = mapStore;
        }

        public void Invoke(ICellComponent[,] Map)
        {
            foreach(var item in mapStore.Landscape)
            {
                Map[item.Coordinate.X, item.Coordinate.Y].Asset = item;
            }

            Next?.Invoke(Map);
        }
    }
} 
