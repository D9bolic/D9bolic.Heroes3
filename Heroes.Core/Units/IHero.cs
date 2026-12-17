using Heroes.Battle.Units.Army;
using System;
using System.Collections.Generic;
using System.Text;

namespace Heroes.Core.Units
{
    public interface IHero
    {
        public string Name { get; }

        public List<IUnit> Army { get; } 
    }
}
