namespace Heroes.Core.Components
{
    public interface IMenuItem : IComponent
    {
        string Id { get; }

        string Caption { get; }
    }
}
