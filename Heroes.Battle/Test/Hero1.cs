using Heroes.Battle.Units.Army;
using Heroes.Core.Units;
using System;
using System.Collections.Generic;
using System.Text;

namespace Heroes.Battle.Test
{
    public class Hero1 : IHero
    {
        public string Name => "Hero 1";

        public List<IUnit> Army => new List<IUnit>
        {
            new Griffin(),
            new Elf(),
        };
    }

    public class Hero2 : IHero
    {
        public string Name => "Hero 2";

        public List<IUnit> Army => new List<IUnit>
        {
            new Pikeman(),
            new Griffin(),
        };
    }
}
