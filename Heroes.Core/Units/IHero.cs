using Heroes.Battle.Units.Army;

namespace Heroes.Core.Units
{
    public interface IHero
    {
        public string Name { get; }

        public List<IUnit> Army { get; } 
    }
}
