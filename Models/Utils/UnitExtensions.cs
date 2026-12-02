using project_war.Models.Interfaces;

namespace project_war.Models.Utils
{
    public static class UnitExtensions
    {
        /// <summary>
        /// Рекурсивно "разворачивает" юнита, если тот обернут в прокси/декораторы.
        /// </summary>
        public static IUnit Unwrap(this IUnit unit)
        {
            while (unit is IUnitWrapper wrapper)
            {
                unit = wrapper.InnerUnit;
            }
            return unit;
        }
    }
}
