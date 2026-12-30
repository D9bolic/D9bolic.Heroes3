using Heroes.Battle.BattleMap.Mapping.Models;
using System.ComponentModel;

namespace Heroes.Battle.Test
{
    internal class Rock : ILandscape
    {
        public string Name => "Rock";

        public string Id => "Battle.Map.Landscape.Rock";

        public event PropertyChangedEventHandler? PropertyChanged;

        public void Dispose()
        {
        }
    }

    internal class Water : ILandscape
    {
        public string Name => "Water";

        public string Id => "Battle.Map.Landscape.Water";

        public event PropertyChangedEventHandler? PropertyChanged;

        public void Dispose()
        {
        }
    }
}
