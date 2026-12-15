using Heroes.Battle.Map;
using Heroes.Core;

namespace Heroes.Battle
{
    public class Battle : IConductor
    {
        IInfoPanel InfoPanel { get; }

        IMap Map { get; }

        IMenu Menu { get; }
        IInitiativeTracker InitiativeTracker { get; }

        public Queue<IComponent> GetRenderOrder()
        {
            return new Queue<IComponent>
            {

            };
        }
    }
}
