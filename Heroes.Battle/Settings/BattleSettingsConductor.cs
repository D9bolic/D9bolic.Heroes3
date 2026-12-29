using Gaming.Core;
using Heroes.Core.Components;
using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Components.Menues;
using Heroes.Core.Events;

namespace Heroes.Battle.Menues
{
    public interface IBattleSettings
    {
        bool IsGridEnabled { get; set; }

        TrackerVisibility TrackerVisibility { get; set; }
    }

    public enum TrackerVisibility
    {
        Name, 
        Allias,

        Both,
    }

    public class BattleSettings : IBattleSettings
    {
        public bool IsGridEnabled { get; set; } = true;

        public TrackerVisibility TrackerVisibility { get; set; } = TrackerVisibility.Both;
    }

    public class BattleSettingsConductor : IConductor
    {
        private readonly IEventBus eventBus;

        public event ComponentChangedEventHandler ComponentChanged;

        public string InputChannel => "Battle.Map.Settings";

        public BattleSettingsConductor(IEventBus eventBus, IBattleSettings setting)
        {
            var boolOptions = new[] { true, false };
            var gridMenuItem = new SliderMenuItem("Show grid",
                boolOptions.Select(x => new SliderOption(x.ToString(), x.ToString(), () => setting.IsGridEnabled.ToString(), () => setting.IsGridEnabled = x)));

            var enumOptions = new[] { TrackerVisibility.Name, TrackerVisibility.Allias, TrackerVisibility.Both };
            var trackerMenuItem = new SliderMenuItem("Show names in tracker",
                enumOptions.Select(x => new SliderOption(x.ToString(), x.ToString(), () => setting.TrackerVisibility.ToString(), () => setting.TrackerVisibility = x)));

            var menu = new SliderMenu(eventBus, "Battle.Map.Settings", new SliderMenuItem[]
            {
                gridMenuItem,
                trackerMenuItem,
            });

            Components = new Grid(new IGridCell?[,]
            {
                {  new GridCell(menu, new Style(HorizontalAlligment.Center, VerticalAlligment.Center, CellsSpan.None)) }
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
