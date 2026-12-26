using Gaming.Core;
using Heroes.Battle.BattleMap;
using Heroes.Battle.BattleMap.Mapping;
using Heroes.Battle.BattleMap.Menues;
using Heroes.Core.Components;
using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Components.Menues;
using Heroes.Core.Events;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Heroes.Battle.Menues
{
    public interface IBattleSettings
    {
        bool IsGridEnabled { get; set; }
    }

    internal class BattleSettingsConductor : IConductor
    {
        private readonly IEventBus eventBus;

        public string InputChannel => "Battle.Map.Settings";

        public BattleSettingsConductor(IEventBus eventBus, IBattleSettings setting)
        {

            var boolOptions = new[] { true, false };
            var gridMenuItem = new SliderMenuItem("Show grid",
                boolOptions.Select(x => new SliderOption(x.ToString(), x.ToString(), () => setting.IsGridEnabled.ToString(), () => setting.IsGridEnabled = x)));

            var menu = new SliderMenu(eventBus, "Battle.Map.Settings", new SliderMenuItem[]
            {
                gridMenuItem,
            });
            Components = new Grid(new IGridCell?[,]
            {
                {  new GridCell(menu, HorizontalAlligment.Center, VerticalAlligment.Center, CellsSpan.None) }
            });
            eventBus.Subscribe<ConfirmationEvent>(OnConfirmation, "Battle.Map.Settings");
            this.eventBus = eventBus;
        }
        public void Dispose()
        {
            eventBus.UnSubscribe<ConfirmationEvent>(OnConfirmation, "Battle.Map.Settings");
        }
        public void OnConfirmation(ConfirmationEvent args)
        {
            eventBus.Publish(new ConductorClosedEvent());
        }

        public IGrid Components { get; }
    }
}
