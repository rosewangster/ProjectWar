using project_war.Models.Interfaces;

namespace project_war.Abilities.Interfaces
{
    /// <summary>
    /// Представляет особую способность юнита (например, выстрел из лука для класса Archer).
    /// </summary>
    public interface ISpecialAbility
    {
        /// <summary>
        /// Применяет особую способность к указанной цели.
        /// </summary>
        /// <param name="owner">Юнит, использующий способность (нужен для получения характеристик)</param>
        /// <param name="target">Цель способности</param>
        void PerformAbility(IUnit owner, IUnit target);
    }
}
