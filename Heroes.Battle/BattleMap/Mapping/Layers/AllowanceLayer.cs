using Heroes.Battle.BattleMap.Logic.Stores;
using Heroes.Battle.BattleMap.Mapping.Models;

namespace Heroes.Battle.BattleMap.Mapping.Layers
{
    public class AllowanceLayer : IMapLayer
    {
        public IMapLayer? Next { get; set; }

        private readonly IBattleStore mapStore;
        private readonly IInitiativeStore initiativeStore;
        private readonly ISelectionStore selectionStore;

        public AllowanceLayer(IBattleStore mapStore, IInitiativeStore initiativeStore, ISelectionStore selectionStore)
        {
            this.mapStore = mapStore;
            this.initiativeStore = initiativeStore;
            this.selectionStore = selectionStore;
        }

        public void Invoke(ICellComponent[,] Map)
        {
            var enemyArmy = mapStore.AttackerArmy.Any(x => x == initiativeStore.ActiveUnit)
                ? mapStore.DefenderArmy
                : mapStore.AttackerArmy;
            foreach (var item in selectionStore.AllowedPoint)
            {
                var cell = Map[item.X, item.Y];
                if(cell.Asset is null || enemyArmy.Contains(cell.Asset))
                {
                    cell.Mutations.Add(Mutations.Allowed);
                }
            }
            Next?.Invoke(Map);
        }
    }
} 
