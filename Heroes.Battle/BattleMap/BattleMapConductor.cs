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
                {
                    new GridCell(InfoPanel, HorizontalAlligment.Center, VerticalAlligment.Top, CellsSpan.None),
                    new GridCell(Map, HorizontalAlligment.Center, VerticalAlligment.Center, CellsSpan.None),
                    new GridCell(Menu, HorizontalAlligment.Center, VerticalAlligment.Top, CellsSpan.None)
                },
                { 
                    new GridCell(InitiativeTracker, HorizontalAlligment.Center, VerticalAlligment.Center, CellsSpan.Rows),
                    GridCell.EmptyCell,
                    GridCell.EmptyCell
                }
            });
        }
    }
}
