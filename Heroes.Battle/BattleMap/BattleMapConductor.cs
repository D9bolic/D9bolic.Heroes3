using Gaming.Core;
using Heroes.Battle.BattleMap.Logic.Stores;
using Heroes.Battle.BattleMap.Menues;
using Heroes.Battle.BattleMap.Utils;
using Heroes.Battle.Menues;
using Heroes.Core.Components;
using Heroes.Core.Components.List;
using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Components.Menues;

namespace Heroes.Battle.BattleMap
{
    public class BattleMapConductor : ConductorBase, IConductor
    {

        public BattleMapConductor(
            IMapComponent map,
            IInitiativeTrackerComponent tracker,
            ISelectionStore selectionStore,
            IEventBus eventBus,
            Func<BattleSettingsConductor> settingsConductorProvider)
        {
            var menu = new Menu(new IMenuItem[]
            {
                new SettingsMenuItem(eventBus, settingsConductorProvider),
                new DefenceMenuItem(eventBus),
                new EndTurnMenuItem(eventBus),
                new SurenderMenuItem(eventBus),
            });

            var infoPanel = new ListBoxComponent(RenderDirection.Vertical,
                handler => selectionStore.PropertyChanged += handler,
                handler => selectionStore.PropertyChanged -= handler,
                () => selectionStore.SelectedAsset.Payload.Select(x => new ListBoxItem(x.Title, x.Text)));
            var infoPanelCell = new GridCell(infoPanel, new Style(HorizontalAlligment.Center, VerticalAlligment.Top, CellsSpan.None));
            var mapCell = new GridCell(map, new Style(HorizontalAlligment.Center, VerticalAlligment.Center, CellsSpan.None));
            var menuCell = new GridCell(menu, new Style(HorizontalAlligment.Center, VerticalAlligment.Top, CellsSpan.None));
            var trackerCell = new GridCell(tracker, new Style(HorizontalAlligment.Center, VerticalAlligment.Center, CellsSpan.Rows));
            Components = new Grid(new IGridCell?[,]
            {
                {   infoPanelCell, mapCell, menuCell, },
                {   trackerCell, null, null, }
            });
            Init();
        }

        public string InputChannel => MapConstants.InputChannel;
    }
}