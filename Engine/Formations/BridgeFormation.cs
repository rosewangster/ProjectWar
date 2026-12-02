using System;
using System.Collections.Generic;
using System.Linq;
using project_war.Engine.Interfaces;
using project_war.Models.Interfaces;
using project_war.Models.Utils;

namespace project_war.Engine.Formations
{
    /// <summary>
    /// Узкий мост: юниты идут в колонне по одному.
    /// Front = первый живой юнит в списке.
    /// </summary>
    public sealed class BridgeFormation : IBattleFormation
    {
        public string DisplayName => "Узкий мост";

        public IReadOnlyList<IUnit?> GetFrontUnits(IArmy army)
        {
            if (army == null)
                return Array.Empty<IUnit?>();

            return new IUnit?[]
            {
                army.Units.FirstOrDefault(u => u != null && u.Health > 0)
            };
        }

        public IUnit? GetFrontUnit(IArmy army)
        {
            var fronts = GetFrontUnits(army);
            return fronts.Count > 0 ? fronts[0] : null;
        }

        public void OnUnitDied(IUnit deadUnit, IArmy army)
        {
            // Ничего не делаем:
            // мертвый автоматически выбывает, следующий в этой формации станет фронтовым.
        }

        public bool CanUseSpecialAbility(IUnit unit, IArmy ownArmy, IArmy enemyArmy)
        {
            if (unit == null || ownArmy == null)
                return false;

            int index = IndexOfUnit(ownArmy, unit);
            return index > 0;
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