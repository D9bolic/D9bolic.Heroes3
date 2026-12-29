using Heroes.Battle.BattleMap.Logic.Stores;
using Heroes.Battle.BattleMap.Mapping.Assets;
using Heroes.Battle.BattleMap.Mapping.Models;

namespace Heroes.Battle.BattleMap.Mapping.Layers
{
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

        public void Invoke(ICellComponent[,] Map)
        {
            FillArmy(mapStore.AttackerArmy, Map);
            FillArmy(mapStore.DefenderArmy, Map);
            Next?.Invoke(Map);
        }

        private void FillArmy(IEnumerable<UnitBattleAsset> army, ICellComponent[,] Map)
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
                    Map[item.Coordinate.X, item.Coordinate.Y].Mutations.Add(Mutations.Active);
                }
            }

        }
    }
} 
