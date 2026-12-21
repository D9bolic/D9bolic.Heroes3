using Heroes.Battle.BattleMap.Mapping.Assets;

namespace Heroes.Battle.BattleMap.Mapping.Models
{
    public interface ICell
    {
        IMapAsset? Asset { get; set; }

        IList<Mutations> Mutations { get; }
    }
}
