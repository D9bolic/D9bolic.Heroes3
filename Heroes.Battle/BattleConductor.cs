using Heroes.Battle.Mapping;
using Heroes.Battle.Units.Army;
using Heroes.Core;

namespace Heroes.Battle
{
    public class BattleConductor : IConductor
    {
        public IInfoPanelComponent InfoPanel { get; }

        public IMapComponent Map { get; }

        public IMenu Menu { get; }

        public IInitiativeTrackerComponent InitiativeTracker { get; }

        public BattleConductor(IInfoPanelComponent infoPanel, IMapComponent map, IInitiativeTrackerComponent tracker)
        {
            InfoPanel = infoPanel;
            Map = map;
            InitiativeTracker = tracker;
        }

        public Queue<IComponent> GetRenderQueue()
        {
            var queue = new Queue<IComponent>();
            queue.Enqueue(InfoPanel);
            queue.Enqueue(Map);
            queue.Enqueue(InitiativeTracker);
            return queue;
        }
    }
}
