using project_war.Models.Interfaces;
using System.Linq;
using System.Collections.Generic;

namespace project_war.Models
{
    public class Army : IArmy
    {
        public string Name { get; }
        public IReadOnlyList<IUnit> Units => _units.AsReadOnly();
        public bool IsDefeated => _units.Count == 0;

        private readonly List<IUnit> _units = new();

        public Army(string name)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }

        public void AddUnit(IUnit unit)
        {
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            _units.Add(unit);
        }

        public void RemoveUnit(IUnit unit)
        {
            if (unit == null) return;
            _units.Remove(unit);
        }

        public IUnit? GetNextActiveUnit()
        {
            // Всегда возвращаем первого живого юнита, пропуская мёртвых
            return _units.FirstOrDefault(u => u.Health > 0);
        }

        public void InsertUnitBefore(IUnit beforeUnit, IUnit newUnit)
        {
            int index = -1;
            for (int i = 0; i < _units.Count; i++)
            {
                var current = _units[i];
                bool match = ReferenceEquals(current, beforeUnit);

                if (match)
                {
                    index = i;
                    break;
                }
            }

            if (index >= 0)
            {
                _units.Insert(index, newUnit);
            }
            else
            {
                _units.Add(newUnit);
            }
        }
    }


}