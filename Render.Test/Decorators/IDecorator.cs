namespace Heroes.UI.Console.Render.Decorators
{
    internal interface IDecorator
    {
        IDecoratedComponent Decorate(IDecoratedComponent renderedComponent);
    }
}
