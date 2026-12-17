using Heroes.Battle.Mapping.Assets;

namespace Heroes.Battle.Mapping.Models
{
    public class Cell : ICell 
    {
        public IMapAsset? Asset { get; set; }

        public IList<Mutations> Mutations { get; } = new List<Mutations>();
    }
}
