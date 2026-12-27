namespace Heroes.UI.Console.Render.Decorators
{
    internal interface IDecorator
    {
        IRenderedComponent Decorate(IRenderedComponent renderedComponent);
    }
}
