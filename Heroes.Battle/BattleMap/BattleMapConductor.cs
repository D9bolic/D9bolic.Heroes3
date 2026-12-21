using Heroes.Battle.BattleMap.Mapping;
using Heroes.Battle.BattleMap.Menues;
using Heroes.Core.Components;

namespace Heroes.Battle.BattleMap
{
    public class BattleMapConductor : IConductor
    {
        public IInfoPanelComponent InfoPanel { get; }

        public IMapComponent Map { get; }

        public Menu Menu { get; }

        public IInitiativeTrackerComponent InitiativeTracker { get; }

        public string InputChannel => MapConstants.InputChannel;

        public BattleMapConductor(IInfoPanelComponent infoPanel,
            IMapComponent map,
            IInitiativeTrackerComponent tracker,
            EndTurnMenuItem endTurnMenuItem,
            DefenceMenuItem defenceMenuItem,
            SurenderMenuItem surenderMenuItem)
        {
            InfoPanel = infoPanel;
            Map = map;
            InitiativeTracker = tracker;
            Menu = new Menu(new IMenuItem[]
            {
                defenceMenuItem,
                endTurnMenuItem,
                surenderMenuItem,
            });
        }

        public IGrid GetGrid()
        {
            return new Grid(new IGridCell[,]
            {
                { new GridCell(InfoPanel), new GridCell(Map), new GridCell(Menu) },
                { new GridCell(InitiativeTracker, CellsSpan.Rows), new EmptyCell(),  new EmptyCell() }
            });
        }
    }
}
