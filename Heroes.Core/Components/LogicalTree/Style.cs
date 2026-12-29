namespace Heroes.Core.Components.LogicalTree
{
    public record Style(HorizontalAlligment HorizontalAlligment = HorizontalAlligment.Center, VerticalAlligment VerticalAlligment = VerticalAlligment.Center, CellsSpan Span = CellsSpan.None);
}

public enum CellsSpan
{
    None,
    Rows,
}

public enum VerticalAlligment
{
    Top,
    Center,
    Down,
}

public enum HorizontalAlligment
{
    Left,
    Center,
    Right,
}