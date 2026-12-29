using Gaming.Core;
using Heroes.Battle.BattleMap.Logic.Stores;
using Heroes.Battle.BattleMap.Mapping.Layers;
using Heroes.Battle.BattleMap.Mapping.Models;
using Heroes.Battle.BattleMap.Utils;
using Heroes.Core.Components;
using Heroes.Core.Logic;

namespace Heroes.Battle.BattleMap
{

    public interface IMapComponent : IComponent
    {
        ICellComponent[,] Map { get; }

        int Rows { get; }

        int Collumns { get; }
    }

    public class MapComponent : NotifierBase<IMapComponent>, IMapComponent, IDisposable
    {
        private readonly IMapLayer? _initial;
        private readonly ISelectionStore selectionStore;
        private readonly IMapStore mapStore;

        public MapComponent(IEnumerable<IMapLayer> layers, IEventBus eventBus, ISelectionStore selectionStore, IMapStore mapStore)
        {
            layers.Aggregate((current, next) =>
            {
                current.Next = next;
                return next;
            });

            _initial = layers.FirstOrDefault();
            this.selectionStore = selectionStore;
            this.mapStore = mapStore;
            mapStore.PropertyChanged += Rerender;
            selectionStore.PropertyChanged += Rerender;
        }

        public void Dispose()
        {
            mapStore.PropertyChanged -= Rerender;
            selectionStore.PropertyChanged -= Rerender;
        }
        private void Rerender(object? sender, System.ComponentModel.PropertyChangedEventArgs args) => OnPropertyChanged(x => x.Map);

        public ICellComponent[,] Map
        {
            get
            {
                var map = new ICellComponent[MapConstants.MapCollumns, MapConstants.MapRows];
                for (var x = 0; x < MapConstants.MapCollumns; x++)
                {
                    for (var y = 0; y < MapConstants.MapRows; y++)
                    {
                        map[x, y] = new Cell();
                    }
                }

                _initial?.Invoke(map);
                return map;
            }
        }

        public int Rows => MapConstants.MapRows;

        public int Collumns => MapConstants.MapCollumns;
    }
}
