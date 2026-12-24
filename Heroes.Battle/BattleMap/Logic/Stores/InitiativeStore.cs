using Heroes.Battle.BattleMap.Mapping.Assets;

namespace Heroes.Battle.BattleMap.Logic.Stores
{
    public interface IInitiativeStore
    {
        UnitBattleAsset? ActiveUnit { get; set; }

        Queue<UnitBattleAsset> Order { get; set; }

        IInitiativeTrackerComponent TrackerComponent { get; set; }
    }

    public class InitiativeStore : IInitiativeStore
    {
        public UnitBattleAsset ActiveUnit { get; set; }

        public Queue<UnitBattleAsset> Order { get; set; }

        public IInitiativeTrackerComponent TrackerComponent { get; set; }
    }
}