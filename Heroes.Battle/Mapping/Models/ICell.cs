using Heroes.Battle.Mapping.Assets;
using System.Drawing;

namespace Heroes.Battle.Mapping.Models
{
    public interface ICell
    {
        IMapAsset? Asset { get; set; }

        IList<Mutations> Mutations { get; }
    }
}
