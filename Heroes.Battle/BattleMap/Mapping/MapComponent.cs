using Gaming.Core;
using Heroes.Battle.BattleMap.Events;
using Heroes.Battle.BattleMap.Logic.Stores;
using Heroes.Battle.BattleMap.Mapping.Layers;
using Heroes.Battle.BattleMap.Mapping.Models;
using Heroes.Core.Components;
using Heroes.Core.Events;

namespace Heroes.Battle.BattleMap.Mapping
{

    public interface IMapComponent : IComponent
    {
        ICell[,] Map { get; }

        int Rows { get; }

        int Collumns { get; }
    }

    public class MapComponent : BattleComponentBase, IMapComponent, IDisposable
    {
        private readonly IMapLayer? _initial;
        private readonly ISelectionStore selectionStore;
        private readonly IMapStore mapStore;

        public MapComponent(IEnumerable<IMapLayer> layers, IEventBus eventBus, ISelectionStore selectionStore, IMapStore mapStore) : base(eventBus)
        {
            layers.Aggregate((current, next) =>
            {
                current.Next = next;
                return next;
            });

            _initial = layers.FirstOrDefault();
            _eventBus = eventBus;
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

        public ICell[,] Map
        {
            get
            {
                var map = new ICell[MapConstants.MapCollumns, MapConstants.MapRows];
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
