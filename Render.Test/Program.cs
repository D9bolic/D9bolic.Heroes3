
using Heroes.Battle.BattleMap.Logic;
using Heroes.Core;
using Heroes.Core.Components;
using Heroes.Core.Components.List;
using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Components.Menues;
using Heroes.Core.Components.Text;
using Heroes.UI.Console.Render;
using Microsoft.Extensions.DependencyInjection;

Console.CursorVisible = false;
var services = new ServiceCollection();
services
    .WithCoreLogic()
    .WithConsoleRender();

using var serviceProvider = services.BuildServiceProvider();
var engine = serviceProvider.GetRequiredService<IRenderEngine>();

var components = serviceProvider.GetServices<IComponentRender>();
var grouped = components
               .GroupBy(x => x.GetType().Assembly.GetName().Name)
               .OrderBy(x => x.Key)
               .ToArray();
var assembliesCount = grouped.Count();
var textBoxes = grouped.Select(assembly => new TextBoxComponent(assembly.Key + assembly.Key)).ToArray();
var listBoxes = grouped.Select(assembly =>
    new ListBoxComponent(RenderDirection.Vertical, assembly
        .OrderBy(x => x.GetType().Name).Select(engine => new ListBoxItem(string.Empty, engine.GetType().Name))
    .ToArray())).ToArray();

var cells = new IGridCell[2, assembliesCount];
for (int col = 0; col < assembliesCount; col++)
{
    cells[0, col] = new GridCell(listBoxes[col], new Style());
    cells[1, col] = new GridCell(textBoxes[col], new Style());
}
var component = new Grid(cells);
engine.Render(component);
Console.ReadKey();

foreach(var box in listBoxes.SelectMany(x => x.Items))
{
    box.Caption += box.Text + "Caption";
}
Console.ReadKey();