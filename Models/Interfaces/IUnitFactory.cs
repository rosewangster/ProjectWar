using System;
using project_war.Abilities.Interfaces;

namespace project_war.Models.Interfaces
{
    /// <summary>
    /// Фабрика для создания отдельных юнитов.
    /// Является абстракцией для инверсии зависимостей в других слоях.
    /// </summary>
    public interface IUnitFactory
    {
        /// <summary>
        /// Создает юнита по его типу (Type).
        /// </summary>
        /// <param name="unitType">Тип юнита (например, typeof(HeavyInfantry)).</param>
        /// <returns>Созданный юнит.</returns>
        IUnit Create(Type unitType);
    }
}
