using Heroes.Battle.Units.Army;

namespace Heroes.Battle.Mapping.Models
{
    public interface ILandscape : IAsset
    {
        public string Id { get; set; }

        public string Name { get; set; }
    }
}
