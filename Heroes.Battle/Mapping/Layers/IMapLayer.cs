using Heroes.Battle.Logic;
using Heroes.Battle.Mapping.Assets;
using Heroes.Battle.Mapping.Models;

namespace Heroes.Battle.Mapping.Layers
{
    public interface IMapLayer
    {
        IMapLayer? Next { get; set; }

        void Invoke(ICell[,] Map);
    }


    public class LandscapeLayer : IMapLayer
    {
        public IMapLayer? Next { get; set; }

        private readonly IMapStore mapStore;

        public LandscapeLayer(IMapStore mapStore
            )
        {
            this.mapStore = mapStore;
        }

        public void Invoke(ICell[,] Map)
        {
            foreach(var item in mapStore.Landscape)
            {
                Map[item.Coordinate.X, item.Coordinate.Y].Asset = item;
            }

            Next?.Invoke(Map);
        }
    }


    public class UnitsLayer : IMapLayer
    {
        public IMapLayer? Next { get; set; }

        private readonly IBattleStore mapStore;
        private readonly IInitiativeStore initiativeStore;

        public UnitsLayer(IBattleStore mapStore, IInitiativeStore initiativeStore)
        {
            this.mapStore = mapStore;
            this.initiativeStore = initiativeStore;
        }

        public void Invoke(ICell[,] Map)
        {
            FillArmy(mapStore.AttackerArmy, Map);
            FillArmy(mapStore.DefenderArmy, Map);
            Next?.Invoke(Map);
        }

        private void FillArmy(IEnumerable<UnitBattleAsset> army, ICell[,] Map)
        {
            var unitMutation = army.Any(x => x == initiativeStore.ActiveUnit)
                ? Mutations.Ally 
                : Mutations.Enemy;

            foreach (var item in army)
            {
                Map[item.Coordinate.X, item.Coordinate.Y].Asset = item;
                Map[item.Coordinate.X, item.Coordinate.Y].Mutations.Add(unitMutation);
                if (item == initiativeStore.ActiveUnit)
                {
                    Map[item.Coordinate.X, item.Coordinate.Y].Mutations.Add(Mutations.Selected);
                }
            }

        }
    }
} 
