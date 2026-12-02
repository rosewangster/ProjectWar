using project_war.Models.Interfaces;
using project_war.Abilities.Interfaces;

namespace project_war.Models.Units
{
    public class Archer : Unit, ISpecialAbility, ICanBeCloned, ICanBeHealed
    {
        // Сила выстрела из лука
        public int Power { get; }

        // Базовая дальность выстрела (в юнитах)
        public int Range { get; }

        /// <summary>
        /// Создаёт лучника.
        /// </summary>
        /// <param name="power">Урон выстрела из лука</param>
        /// <param name="range">Максимальная дальность выстрела (случайное значение от 1 до range - свой индекс)</param>
        public Archer(int power = 25, int range = 10)
            : base(health: 50, attackDamage: 10, defense: 3, cost: 40)
        {
            Power = power;
            Range = range;
        }

        public void PerformAbility(IUnit owner, IUnit target)
        {
            if (target != null && target.Health > 0)
            {
                target.TakeDamage(Power);
            }
        }

        /// <summary>
        /// Создаёт полностью идентичного клона лучника.
        /// </summary>
        public IUnit Clone()
        {
            return new Archer(Power, Range)
            {
                Health = Health
            };
        }
    }
}