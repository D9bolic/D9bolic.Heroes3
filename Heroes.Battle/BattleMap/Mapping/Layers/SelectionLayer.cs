using Heroes.Battle.BattleMap.Logic.Stores;
using Heroes.Battle.BattleMap.Mapping.Models;

namespace Heroes.Battle.BattleMap.Mapping.Layers
{
    public class SelectionLayer : IMapLayer
    {
        public IMapLayer? Next { get; set; }

        private readonly IBattleStore mapStore;
        private readonly IInitiativeStore initiativeStore;
        private readonly ISelectionStore selectionStore;

        public SelectionLayer(IBattleStore mapStore, IInitiativeStore initiativeStore, ISelectionStore selectionStore)
        {
            this.mapStore = mapStore;
            this.initiativeStore = initiativeStore;
            this.selectionStore = selectionStore;
        }

        public void Invoke(ICellComponent[,] Map)
        {
            Map[selectionStore.CurrentPoint.X, selectionStore.CurrentPoint.Y].Mutations.Add(Mutations.Selected);
            Next?.Invoke(Map);
        }
    }
} 
