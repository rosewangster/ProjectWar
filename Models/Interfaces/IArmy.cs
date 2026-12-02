using System.Collections.Generic;

namespace project_war.Models.Interfaces
{
    /// <summary>
    /// Представляет абстракцию армии, состоящей из списка юнитов.
    /// </summary>
    public interface IArmy
    {
        /// <summary>
        /// Имя/название армии.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Список всех юнитов, состоящих в армии.
        /// </summary>
        IReadOnlyList<IUnit> Units { get; }

        /// <summary>
        /// Флаг, указывающий, уничтожена ли армия (все ли юниты погибли).
        /// </summary>
        bool IsDefeated { get; }

        /// <summary>
        /// Добавляет нового юнита в армию.
        /// </summary>
        /// <param name="unit">Добавляемый юнит.</param>
        void AddUnit(IUnit unit);

        /// <summary>
        /// Удаляет юнита из армии (например, если он погиб).
        /// </summary>
        /// <param name="unit">Труп юнита.</param>
        void RemoveUnit(IUnit unit);

        /// <summary>
        /// Добавляет клона перед магом.
        /// </summary>
        void InsertUnitBefore(IUnit afterUnit, IUnit newUnit);

        /// <summary>
        /// Возвращает следующего юнита, который должен сделать ход.
        /// </summary>
        /// <returns>Юнит, чья очередь ходить, или null, если живых юнитов в армии не осталось.</returns>
        IUnit? GetNextActiveUnit();
    }
}
