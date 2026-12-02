using System;
using System.Collections.Generic;
using System.Linq;
using project_war.Abilities.Interfaces;
using project_war.Models.Interfaces;
using project_war.Models.Units;

namespace project_war.Models.Factories
{
    /// <summary>
    /// Реализация <see cref="IArmyFactory"/>, использующая <see cref="IUnitFactory"/>
    /// для создания конкретных юнитов. Поддерживает текущие типы юнитов в проекте.
    /// </summary>
    /// <remarks>
    /// Инициализирует новый экземпляр <see cref="ArmyFactory"/>.
    /// </remarks>
    /// <param name="unitFactory">Фабрика для создания юнитов (обязательна).</param>
    public sealed class ArmyFactory(IUnitFactory unitFactory) : IArmyFactory
    {
        private static readonly Type[] SupportedUnitTypes =
        {
            typeof(LightInfantry),
            typeof(HeavyInfantry),
            typeof(Archer),
            typeof(Healer),
            typeof(Wizard),
            typeof(GulyayGorod)
        };

        private readonly IUnitFactory _unitFactory = unitFactory ?? throw new ArgumentNullException(nameof(unitFactory));

        /// <inheritdoc />
        public IArmy CreateRandomArmy(int maxCost)
        {
            if (maxCost <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxCost), "maxCost must be positive.");
            }

            var army = new Models.Army($"Random Army ({maxCost})");
            var rnd = Random.Shared;

            // Для простоты: покупаем конкретные объекты (исп. unitFactory) пока есть бюджет.
            // Выбираем случайный тип из тех, что помещаются в оставшийся бюджет.
            int remaining = maxCost;

            while (true)
            {
                // Выбираем типы, в которых стоимость <= remaining
                var affordable = SupportedUnitTypes
                    .Select(t => (Type: t, Cost: GetUnitCost(t)))
                    .Where(x => x.Cost <= remaining)
                    .ToArray();

                if (affordable.Length == 0)
                {
                    break;
                }

                var pick = affordable[rnd.Next(affordable.Length)];
                var unit = _unitFactory.Create(pick.Type);
                army.AddUnit(unit);
                remaining -= unit.Cost;
            }

            return army;
        }

        /// <inheritdoc />
        public IArmy CreateManualArmy(Dictionary<Type, int> unitCounts, int maxCost)
        {
            if (unitCounts == null) throw new ArgumentNullException(nameof(unitCounts));
            if (maxCost <= 0) throw new ArgumentOutOfRangeException(nameof(maxCost), "maxCost must be positive.");

            var army = new Models.Army("Manual Army");
            var totalCost = 0;

            // Проверяем типы и создаём юниты
            foreach (var kvp in unitCounts)
            {
                var unitType = kvp.Key ?? throw new ArgumentException("Unit type key must not be null.", nameof(unitCounts));
                var count = kvp.Value;

                if (count < 0)
                {
                    throw new ArgumentException("Unit count must be non-negative.", nameof(unitCounts));
                }

                if (!SupportedUnitTypes.Contains(unitType))
                {
                    throw new ArgumentException($"Unsupported unit type: {unitType.FullName}", nameof(unitCounts));
                }

                for (var i = 0; i < count; i++)
                {
                    var unit = _unitFactory.Create(unitType);
                    army.AddUnit(unit);
                    totalCost += unit.Cost;

                    if (totalCost > maxCost)
                    {
                        throw new InvalidOperationException($"Total cost exceeded maxCost ({maxCost}).");
                    }
                }
            }

            return army;
        }

        /// <summary>
        /// Возвращает стоимость образцового юнита данного типа.
        /// Создаём экземпляр через фабрику и читаем поле Cost.
        /// </summary>
        private int GetUnitCost(Type unitType)
        {
            var sample = _unitFactory.Create(unitType);
            return sample.Cost;
        }

        /// <inheritdoc />
        public IArmy CreateEmptyArmy(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty.", nameof(name));
            return new Models.Army(name);
        }
    }
}