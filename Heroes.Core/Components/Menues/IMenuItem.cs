namespace Heroes.Core.Components.Menues
{
    public interface IMenuItem : IComponent
    {
        string Id { get; }

        string Prefix { get; }

        string Caption { get; }
    }
}
