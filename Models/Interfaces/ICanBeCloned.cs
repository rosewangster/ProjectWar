using System;

namespace project_war.Models.Interfaces
{
    /// <summary>
    /// Маркерный интерфейс для юнитов, которых можно клонировать.
    /// </summary>
    public interface ICanBeCloned
    {
        /// <summary>
        /// Создает копию юнита с текущими параметрами.
        /// </summary>
        IUnit Clone();
    }
}