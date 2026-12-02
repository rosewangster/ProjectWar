using System;
using project_war.Models.Interfaces;

namespace project_war.Models.Buffs
{
    public abstract class BuffDecoratorBase : IUnitWrapper
    {
        protected readonly IUnit _innerUnit;

        protected BuffDecoratorBase(IUnit unit) =>
            _innerUnit = unit ?? throw new ArgumentNullException(nameof(unit));

        public IUnit InnerUnit => _innerUnit;

        public event Action<IUnit>? OnDied
        {
            add => _innerUnit.OnDied += value;
            remove => _innerUnit.OnDied -= value;
        }

        public event Action<IUnit, int>? OnHealthChanged
        {
            add => _innerUnit.OnHealthChanged += value;
            remove => _innerUnit.OnHealthChanged -= value;
        }

        public virtual int Health
        {
            get => _innerUnit.Health;
            set => _innerUnit.Health = value;
        }

        public virtual int AttackDamage => _innerUnit.AttackDamage;
        public virtual int Defense => _innerUnit.Defense;
        public virtual int Cost => _innerUnit.Cost;

        public virtual void Hit(IUnit target) => _innerUnit.Hit(target);
        public virtual void TakeDamage(int damage) => _innerUnit.TakeDamage(damage);


        public abstract double RemoveChance { get; }
        public abstract string BuffName { get; }

        public abstract int AttackBonus { get; }
        public abstract int DefenseBonus { get; }
    }
}