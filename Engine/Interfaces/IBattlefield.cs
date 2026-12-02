using System;
using project_war.Models.Interfaces;

namespace project_war.Engine.Interfaces
{
    /// <summary>
    /// Игровой движок (Поле боя). Управляет процессом боя между армиями.
    /// Оповещение об изменениях состояния происходит через события (Events),
    /// чтобы избежать прямого вывода текста в консоль из этого класса.
    /// </summary>
    public interface IBattlefield
    {
        IBattleFormation CurrentFormation { get; }
        void SetFormation(IBattleFormation formation);

        /// <summary>
        /// Событие, срабатывающее, когда один юнит атакует другого.
        /// Аргументы: атакующий, цель, нанесенный урон.
        /// </summary>
        event Action<IUnit, IUnit, int> OnUnitAttacked;

        /// <summary>
        /// Событие, срабатывающее при смерти юнита.
        /// Аргумент: погибший юнит.
        /// </summary>
        event Action<IUnit> OnUnitDied;

        /// <summary>
        /// Событие, срабатывающее при использовании способности (например, выстрел лучника).
        /// Аргументы: атакующий, цель, нанесенный урон.
        /// </summary>
        event Action<IUnit, IUnit, int> OnSpecialAbilityUsed;

        /// <summary>
        /// Запускает или проводит математику одного акта боя 
        /// (выбор целей, сверка инициатив, вызов метода Hit() и т.д.).
        /// </summary>
        void ResolveCombat();
    }
}
