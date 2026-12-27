namespace Heroes.UI.Console.Render.Infrastructure
{
    internal class ComponentRerender
    {
        public IRenderedComponent From { get; set; }

        public IRenderedComponent To { get; set; }

        public int OffsetX { get; set; }

        public int OffsetY { get; set; }

    }
}
