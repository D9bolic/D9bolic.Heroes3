using Gaming.Core;
using Heroes.Battle.BattleMap;
using Heroes.Battle.BattleMap.Logic;
using Heroes.Core.Components;
using Heroes.Core.Components.List;
using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Components.Menues;
using Heroes.Core.Components.Text;
using Heroes.Core.Events;

namespace Heroes.Core
{
    public class EnginesConductor : ConductorBase, IConductor
    {
        private readonly IEventBus eventBus;

        public string InputChannel => "Core.Settings.Engines";

        public EnginesConductor(IEnumerable<IEngine> engines, IEventBus eventBus)
        {
            var grouped = engines
                .GroupBy(x => x.GetType().Assembly.GetName().Name)
                .OrderBy(x => x.Key)
                .ToArray();
            var assembliesCount = grouped.Count();
            var textBoxes = grouped.Select(assembly => new TextBoxComponent(assembly.Key)).ToArray();
            var listBoxes = grouped.Select(assembly =>
                new ListBoxComponent(RenderDirection.Vertical, assembly.OrderBy(x => x.Name).Select(engine => new ListBoxItem(string.Empty, engine.Name))
                .ToArray())).ToArray();

            var grid = new IGridCell[2, assembliesCount];
            for (int col = 0; col < assembliesCount; col++)
            {
                grid[0, col] = new GridCell(textBoxes[col], new Style());
                grid[1, col] = new GridCell(listBoxes[col], new Style());
            }
            Components = new Grid(grid);
            Init();
            this.eventBus = eventBus;
            eventBus.Subscribe<CancelEvent>(OnCancel, InputChannel);
        }

        private void OnCancel(CancelEvent cancelEvent) 
        {
            eventBus.Publish(new ConductorClosedEvent());
        }

        public override void Dispose()
        {
            base.Dispose();
            eventBus.UnSubscribe<CancelEvent>(OnCancel, InputChannel);
        }
    }
}
