using System;
using project_war.Models.Interfaces;
using project_war.Abilities.Interfaces;
using project_war.Models.Utils;

namespace project_war.Models.Units
{
    public class Healer : Unit, ICanBeHealed, ISpecialAbility
    {
        public int Power { get; }
        public int Range { get; }

        public Healer(int power = 10, int range = 4)
            : base(health: 60, attackDamage: 4, defense: 5, cost: 60)
        {
            Power = power;
            Range = range;
        }

        public void PerformAbility(IUnit owner, IUnit target)
        {
            var unwrappedTarget = target.Unwrap();

            if (unwrappedTarget == this || unwrappedTarget is HeavyInfantry || unwrappedTarget is not ICanBeHealed)
                return;

            if (target.Health <= 0)
                return;

            int healAmount = Math.Abs(Power);
            int maxHealth = GetMaxHealth(unwrappedTarget);
            int missingHealth = maxHealth - target.Health;
            int actualHeal = Math.Min(healAmount, missingHealth);

            if (actualHeal > 0)
            {
                target.Health += actualHeal;
            }
        }

        public IUnit? FindBestHealTarget(int healerIndex, IArmy ownArmy)
        {
            IUnit? bestTarget = null;
            int maxMissingHealth = 0;

            for (int i = 0; i < ownArmy.Units.Count; i++)
            {
                var wrappedUnit = ownArmy.Units[i];
                var unit = wrappedUnit.Unwrap();

                if (unit == this || unit.Health <= 0 || unit is HeavyInfantry || unit is not ICanBeHealed)
                    continue;

                int distance = Math.Abs(i - healerIndex);
                if (distance > Range)
                    continue;

                int missingHealth = GetMaxHealth(unit) - unit.Health;
                if (missingHealth > maxMissingHealth)
                {
                    maxMissingHealth = missingHealth;
                    bestTarget = wrappedUnit;
                }
            }
            return bestTarget;
        }

        private static int GetMaxHealth(IUnit unit)
        {
            return unit switch
            {
                HeavyInfantry => 120,
                LightInfantry => 60,
                Archer => 50,
                Healer => 60,
                Wizard => 50,
                _ => 50
            };
        }
    }
}
