using Heroes.Battle.BattleMap.Mapping.Assets;
using Heroes.Core.Components;

namespace Heroes.Battle.BattleMap.Mapping.Models
{
    public interface ICellComponent : IComponent
    {
        IMapAsset? Asset { get; set; }

        IList<Mutations> Mutations { get; }
    }
}
