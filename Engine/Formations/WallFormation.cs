using System;
using System.Collections.Generic;
using System.Linq;
using project_war.Engine.Interfaces;
using project_war.Models.Interfaces;
using project_war.Models.Utils;

namespace project_war.Engine.Formations
{
    /// <summary>
    /// Стенка на стенку:
    /// все юниты выходят на фронт одновременно.
    /// A1 бьёт B1, A2 бьёт B2, A3 бьёт B3 и так далее.
    /// SpecialAbility доступна только если напротив юнита нет живого врага.
    /// </summary>
    public sealed class WallFormation : IBattleFormation
    {
        public string DisplayName => "Стенка на стенку";

        public IReadOnlyList<IUnit?> GetFrontUnits(IArmy army)
        {
            if (army == null)
                return Array.Empty<IUnit?>();

            // Все живые юниты выходят на фронт одновременно.
            return army.Units
                .Where(u => u != null && u.Health > 0)
                .Select(u => (IUnit?)u)
                .ToList();
        }

        public IUnit? GetFrontUnit(IArmy army)
        {
            if (army == null)
                return null;

            return army.Units.FirstOrDefault(u => u != null && u.Health > 0);
        }

        public void OnUnitDied(IUnit deadUnit, IArmy army)
        {
            // Ничего не делаем.
        }

        public bool CanUseSpecialAbility(IUnit unit, IArmy ownArmy, IArmy enemyArmy)
        {
            if (unit == null || ownArmy == null || enemyArmy == null)
                return false;

            int index = IndexOfUnit(ownArmy, unit);
            if (index < 0)
                return false;

            var enemyFronts = GetFrontUnits(enemyArmy);

            // Если напротив есть живой враг в той же "позиции" — способность нельзя.
            if (index < enemyFronts.Count && enemyFronts[index] != null && enemyFronts[index]!.Health > 0)
                return false;

            return true;
        }

        private static int IndexOfUnit(IArmy army, IUnit unit)
        {
            var needle = unit.Unwrap();

            for (int i = 0; i < army.Units.Count; i++)
            {
                var current = army.Units[i];
                if (current == null)
                    continue;

                if (ReferenceEquals(current.Unwrap(), needle))
                    return i;
            }

            return -1;
        }
    }
}