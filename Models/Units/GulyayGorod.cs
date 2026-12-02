using System;
using project_war.Models.Interfaces;
using MedievalRussia;

namespace project_war.Models.Units
{
    /// <summary>
    /// Гуляй-город (реализована через паттерн Adapter для внешней DLL).
    /// </summary>
    public class GulyayGorod : IUnit
    {
        private readonly MedievalRussia.GulyayGorod _adaptee;

        /// <summary>
        /// Создаёт Гуляй-город с базовыми характеристиками (200 HP, 10 Defense).
        /// </summary>
        public GulyayGorod()
        {
            _adaptee = new MedievalRussia.GulyayGorod(200, 10);
        }

        public event Action<IUnit>? OnDied;
        public event Action<IUnit, int>? OnHealthChanged;

        /// <summary>
        /// Текущее здоровье. Возвращает 0 если юнит уничтожен —
        /// <see cref="GulyayGorod.GetHealth"/> бросает исключение при hp ≤ 0,
        /// поэтому используем <see cref="GulyayGorod.HasDestroyed"/> как защиту.
        /// </summary>
        public int Health
        {
            get => _adaptee.HasDestroyed ? 0 : _adaptee.GetHealth();
            set { /* GulyayGorod не поддерживает прямую установку HP */ }
        }

        /// <summary>
        /// Гуляй-город является защитным сооружением и не наносит урон.
        /// </summary>
        public int AttackDamage => 0;

        public int Defense => _adaptee.Defence;

        public int Cost => 50;

        /// <summary>
        /// Гуляй-город не атакует.
        /// </summary>
        public void Hit(IUnit target)
        {
            // Защитное сооружение — атака не предусмотрена
        }

        public void TakeDamage(int damage)
        {
            int oldHealth = Health;
            _adaptee.ReduceHealth(damage);
            int newHealth = Health;
            
            int delta = newHealth - oldHealth;
            if (delta != 0)
            {
                OnHealthChanged?.Invoke(this, delta);
            }
            if (oldHealth > 0 && newHealth <= 0)
            {
                OnDied?.Invoke(this);
            }
        }
    }
}
