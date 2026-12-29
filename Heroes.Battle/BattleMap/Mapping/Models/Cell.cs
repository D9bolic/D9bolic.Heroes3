using Heroes.Battle.BattleMap.Mapping.Assets;
using Heroes.Core.Logic;
using System.ComponentModel;

namespace Heroes.Battle.BattleMap.Mapping.Models
{
    public class Cell : NotifierBase<ICellComponent>, ICellComponent 
    {
        private IMapAsset? _asset = null;

        public IMapAsset? Asset 
        {
            get => _asset;
            set
            {
                _asset = value;
                OnPropertyChanged(x => x.Asset);
            }
        }

        public IList<Mutations> Mutations { get; } = new List<Mutations>();

        public void Dispose()
        {
        }
    }
}
