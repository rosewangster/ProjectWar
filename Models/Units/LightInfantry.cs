using System;
using System.Collections.Generic;
using project_war.Models.Interfaces;
using project_war.Models.Buffs;
using project_war.Abilities.Interfaces;
using project_war.Models.Utils;

namespace project_war.Models.Units
{
    public class LightInfantry : Unit, ISpecialAbility, ICanBeCloned, ICanBeHealed
    {
        private const double ACTIVATE_CHANCE = 0.7;

        public LightInfantry() : base(health: 60, attackDamage: 15, defense: 5, cost: 25) { }

        // Поля для замены ссылки в армии и для логгера
        public IUnit? LastDecoratedUnit { get; set; }
        public string? LastAppliedBuffName { get; private set; }
        public int LastAppliedBuffAtkBonus { get; private set; }
        public int LastAppliedBuffDefBonus { get; private set; }

        public IUnit Clone() => new LightInfantry() { Health = Health };

        public void PerformAbility(IUnit owner, IUnit target)
        {
            LastDecoratedUnit = null;
            LastAppliedBuffName = null;
            LastAppliedBuffAtkBonus = 0;
            LastAppliedBuffDefBonus = 0;

            if (Random.Shared.NextDouble() >= ACTIVATE_CHANCE) return;

            var realTarget = target.Unwrap();
            if (realTarget is not HeavyInfantry) return;

            var available = new List<(string Name, Func<IUnit, BuffDecoratorBase> Create)>();
            if (!HasBuffOfType<ShieldBuff>(target)) available.Add(("Щит", u => new ShieldBuff(u)));
            if (!HasBuffOfType<HelmBuff>(target)) available.Add(("Шлем", u => new HelmBuff(u)));
            if (!HasBuffOfType<HorseBuff>(target)) available.Add(("Конь", u => new HorseBuff(u)));
            if (!HasBuffOfType<SpearBuff>(target)) available.Add(("Копьё", u => new SpearBuff(u)));

            if (available.Count == 0) return;

            var chosen = available[Random.Shared.Next(available.Count)];
            var decorated = chosen.Create(target);

            LastDecoratedUnit = decorated;
            LastAppliedBuffName = chosen.Name;

            if (decorated is BuffDecoratorBase buff)
            {
                LastAppliedBuffAtkBonus = buff.AttackBonus;
                LastAppliedBuffDefBonus = buff.DefenseBonus;
            }
        }

        private static bool HasBuffOfType<T>(IUnit unit) where T : BuffDecoratorBase
        {
            var current = unit;
            while (current is IUnitWrapper wrapper)
            {
                if (current is T) return true;
                current = wrapper.InnerUnit;
            }
            return false;
        }
    }
}