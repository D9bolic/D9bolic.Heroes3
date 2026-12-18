using Gaming.Core;
using Heroes.Battle.Events;
using Heroes.Battle.Logic.Stores;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Heroes.Battle.Logic.Engines
{
    internal interface IAttackEngine : IBattleEngine
    {

    }

    internal class AttackEngine : IAttackEngine
    {
        private readonly IEventBus _eventBus;
        private readonly ISelectionStore selectionStore;
        private readonly IBattleStore battleStore;

        private readonly IMapStore mapStore;
        private readonly IInitiativeStore initiativeStore;

        public AttackEngine(IEventBus eventBus,
            ISelectionStore SelectionStore,
            IInitiativeStore initiativeStore,
            IBattleStore battleStore,
            IMapStore mapStore)
        {
            _eventBus = eventBus;
            this.selectionStore = SelectionStore;
            this.battleStore = battleStore;
            _eventBus.Subscribe<ConfirmationEvent>(OnConfirmation);
            this.mapStore = mapStore;
            this.initiativeStore = initiativeStore;
        }

        public void Dispose()
        {
            _eventBus.UnSubscribe<ConfirmationEvent>(OnConfirmation);
        }

        public void OnConfirmation(ConfirmationEvent args)
        {
            var currentCell = selectionStore.CurrentPoint;
            if (!selectionStore.AllowedPoint.Contains(currentCell))
            {
                return;
            }

            var defender = battleStore.AttackerArmy.Union(battleStore.DefenderArmy).FirstOrDefault(x => x.Coordinate == currentCell);
            if (defender is null)
            {
                return;
            }

            var attacker = initiativeStore.ActiveUnit;
            var attackerDamage = Random.Shared.Next(attacker.Unit.DamageMin, attacker.Unit.DamageMax);
            var nearPoints = defender.Coordinate.GetPointsInSquare(1);
            var isNear = nearPoints.Contains(defender.Coordinate);
            defender.HitPoints -= attacker.Unit.IsRanger && isNear
                ? attackerDamage / 2 
                : attackerDamage;

            if (defender.HitPoints <= 0)
            {
                battleStore.AttackerArmy.Remove(defender);
                battleStore.DefenderArmy.Remove(defender);
                _eventBus.Publish(new UnitDiedEvent
                {
                    Unit = defender,
                });
                return;
            }


            if (!defender.HasCounterAttack)
            {
                _eventBus.Publish(new TurnFinishedEvent());
            }

            var defenderDamage = Random.Shared.Next(defender.Unit.DamageMin, defender.Unit.DamageMax);
            attacker.HitPoints -= defender.Unit.IsRanger && isNear
                ? defenderDamage / 2
                : defenderDamage;

            if (attacker.HitPoints <= 0)
            {
                battleStore.AttackerArmy.Remove(attacker);
                battleStore.DefenderArmy.Remove(attacker);
                _eventBus.Publish(new UnitDiedEvent
                {
                    Unit = attacker,
                });
            }
            else
            {
                _eventBus.Publish(new TurnFinishedEvent());
            }
        }
    }
}
