using Heroes.Battle.Units.Army;
using Heroes.Core.Units;
using System.Drawing;

namespace Heroes.Battle.Mapping.Assets
{
    public class UnitBattleAsset(IUnit unit, IHero hero) : IMapAsset
    {
        public string Id => unit.Id;

        public Point Coordinate { get ; set ; }

        public IUnit Unit => unit;

        public IHero Hero => hero;
    }
}
