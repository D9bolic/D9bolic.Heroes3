using Heroes.Battle.BattleMap.Mapping.Assets;

namespace Heroes.Battle.BattleMap.Mapping.Models
{
    public class Cell : ICell 
    {
        public IMapAsset? Asset { get; set; }

        public IList<Mutations> Mutations { get; } = new List<Mutations>();
    }
}
