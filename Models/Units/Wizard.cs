using System;
using project_war.Abilities.Interfaces;
using project_war.Models.Interfaces;
using project_war.Models.Utils;

namespace project_war.Models.Units
{
    /// <summary>
    /// Маг — клонирует союзников с вероятностью.
    /// </summary>
    public class Wizard : Unit, ISpecialAbility
    {
        private const int DefaultCloneChance = 10;
        private const int DefaultRange = 4;

        public int CloneChancePercent { get; }
        public int Range { get; }

        /// <summary>
        /// Последний созданный клон. Используется движком для вставки клона в армию.
        /// </summary>
        public IUnit? LastCreatedClone { get; private set; }

        /// <summary>
        /// Локальное событие результата клонирования:
        /// delta = 0  -> клон создан успешно
        /// delta = -1 -> клонирование не удалось
        /// </summary>
        public event Action<IUnit, IUnit?, int>? OnSpecialAbilityUsed;

        public Wizard(int cloneChancePercent = DefaultCloneChance)
            : base(health: 50, attackDamage: 7, defense: 4, cost: 60)
        {
            CloneChancePercent = cloneChancePercent;
            Range = DefaultRange;
        }

        /// <summary>
        /// Пытается клонировать цель.
        /// Клонировать можно только Archer и LightInfantry.
        /// </summary>
        public void PerformAbility(IUnit owner, IUnit target)
        {
            LastCreatedClone = null;

            if (target == null)
            {
                OnSpecialAbilityUsed?.Invoke(owner, null, -1);
                return;
            }

            var realTarget = target.Unwrap();

            if (realTarget is not ICanBeCloned cloneable /*|| realTarget is not (Archer or LightInfantry)*/)
            {
                OnSpecialAbilityUsed?.Invoke(owner, target, -1);
                return;
            }

            if (Random.Shared.Next(100) >= CloneChancePercent)
            {
                OnSpecialAbilityUsed?.Invoke(owner, target, -1);
                return;
            }

            LastCreatedClone = cloneable.Clone();
            OnSpecialAbilityUsed?.Invoke(owner, target, 0);
        }

        /// <summary>
        /// Находит лучшую цель для клонирования (с максимальным HP).
        /// Можно клонировать только Archer и LightInfantry.
        /// </summary>
        public IUnit? FindBestCloneTarget(int wizardIndex, IArmy ownArmy)
        {
            IUnit? bestTarget = null;
            int maxHealth = 0;

            for (int i = 0; i < ownArmy.Units.Count; i++)
            {
                var wrappedUnit = ownArmy.Units[i];
                var unit = wrappedUnit.Unwrap();

                if (unit == this || unit.Health <= 0)
                    continue;

                if (unit is not ICanBeCloned cloneable /*(Archer or LightInfantry)*/)
                    continue;

                if (unit.Health > maxHealth)
                {
                    maxHealth = unit.Health;
                    bestTarget = wrappedUnit;
                }
            }

            return bestTarget;
        }

        /// <summary>
        /// Помещает созданного клона в армию перед магом.
        /// </summary>
        public void PlaceCloneInArmy(IArmy army, IUnit clone, IUnit ownerUnit)
        {
            army.InsertUnitBefore(ownerUnit, clone);
        }
    }
}