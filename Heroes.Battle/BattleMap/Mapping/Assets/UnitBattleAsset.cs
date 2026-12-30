using Heroes.Battle.BattleMap.Logic.Engines.SelectionAssets;
using Heroes.Battle.Units.Army;
using Heroes.Core.Units;
using System.ComponentModel;
using System.Drawing;

namespace Heroes.Battle.BattleMap.Mapping.Assets
{
    public class UnitBattleAsset(IUnit unit, IHero hero) : IMapAsset
    {
        public string Id => unit.Id;

        public Point Coordinate { get ; set ; }

        public IUnit Unit => unit;

        public IHero Hero => hero;

        public int HitPoints { get; set; } = unit.HitPoints;

        public bool HasMoved { get; set; } = false;

        public bool HasCounterAttack { get; set; } = true;

        public event PropertyChangedEventHandler? PropertyChanged;

        public void Dispose()
        {
        }

        public ISelectedAsset ToSelectedAsset() => new UnitSelectionAsset(this);
    }
}
