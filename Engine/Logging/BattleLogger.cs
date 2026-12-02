using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using project_war.Engine.Interfaces;
using project_war.Engine.Formations;
using project_war.Models.Interfaces;
using project_war.Models.Units;
using project_war.Models.Buffs;
using project_war.Models.Utils;
using project_war.UI;

namespace project_war.Engine.Logging
{
    /// <summary>
    /// Собирает события боя из движка и формирует логи.
    /// </summary>
    public class BattleLogger : IDisposable
    {
        private const int DefaultLogCapacity = 200;
        private readonly IBattlefield _battlefield;
        private readonly Func<IReadOnlyList<IArmy>> _armiesProvider;

        private readonly ConcurrentQueue<string> _eventLog = new();
        private readonly ConcurrentQueue<string> _roundEventLog = new();
        private int _currentRound = 0;

        public BattleLogger(IBattlefield battlefield, Func<IReadOnlyList<IArmy>> armiesProvider, int initialRound = 0)
        {
            _battlefield = battlefield ?? throw new ArgumentNullException(nameof(battlefield));
            _armiesProvider = armiesProvider ?? throw new ArgumentNullException(nameof(armiesProvider));
            _currentRound = initialRound;

            _battlefield.OnUnitAttacked += OnUnitAttacked;
            _battlefield.OnUnitDied += OnUnitDied;
            _battlefield.OnSpecialAbilityUsed += OnSpecialAbilityUsed;
        }

        /// <summary>
        /// Обновляет счетчик раундов для добавления номера раунда в новые лог-сообщения.
        /// </summary>
        /// <param name="round">Стартовый номер нового раунда.</param>
        public void SetRound(int round)
        {
            _currentRound = round;
        }

        /// <summary>
        /// Очищает временный журнал событий, касающийся исключительно последнего сыгранного раунда.
        /// Вызывается между шагами боя.
        /// </summary>
        public void ClearRoundEvents()
        {
            while (_roundEventLog.TryDequeue(out _)) { }
        }

        /// <summary>
        /// Возвращает массив строк с событиями только последнего раунда.
        /// </summary>
        public string[] GetRoundEvents() => _roundEventLog.ToArray();

        /// <summary>
        /// Возвращает массив всех строк событий боя за всю игру с учетом лимита емкости.
        /// </summary>
        public string[] GetAllEvents() => _eventLog.ToArray();

        private void OnUnitAttacked(IUnit attacker, IUnit target, int damage)
        {
            int hpBefore = target.Health + Math.Max(0, damage);
            var msg = $"{Timestamp()} АТАКА: {DescribeUnit(attacker)} -> {DescribeUnit(target)}  урон:{damage}  HP_цели:{hpBefore}->{target.Health}";
            EnqueueEvent(msg);
        }

        private void OnUnitDied(IUnit dead)
        {
            var msg = $"{Timestamp()} ПОГИБ: {DescribeUnit(dead)}";
            EnqueueEvent(msg);
        }

        private void OnSpecialAbilityUsed(IUnit owner, IUnit target, int damage)
        {
            var realOwner = Unwrap(owner);
            var realTarget = Unwrap(target);

            string actionName;
            string details;

            if (realOwner is Healer)
            {
                actionName = "ЛЕЧЕНИЕ";

                int healAmount = (-1) * damage;
                int hpAfter = target.Health;
                int hpBefore = Math.Max(0, hpAfter - healAmount);

                details = $"{DescribeUnit(owner)} исцелил {DescribeUnit(target)}  лечение:{healAmount} HP_цели:{hpBefore}->{hpAfter}";
            }
            else if (realOwner is Wizard)
            {
                if (damage < 0)
                {
                    actionName = "КЛОНИРОВАНИЕ (НЕУДАЧА)";
                    details = $"{DescribeUnit(owner)} попытался клонировать {DescribeUnit(target)}";
                }
                else
                {
                    actionName = "КЛОНИРОВАНИЕ";
                    details = $"{DescribeUnit(owner)} клонировал {DescribeUnit(target)}  результат:успешно";
                }
            }
            else if (realOwner is Archer)
            {
                actionName = "ВЫСТРЕЛ";

                int hpAfter = Math.Max(0, target.Health);
                int hpBefore = hpAfter + Math.Max(0, damage);

                details = $"{DescribeUnit(owner)} выстрелил в {DescribeUnit(target)}  урон:{damage} HP_цели:{hpBefore}->{hpAfter}";
            }
            else if (realOwner is LightInfantry light && light.LastAppliedBuffName != null)
            {
                actionName = "БАФФ";

                var stats = new List<string>();
                if (light.LastAppliedBuffAtkBonus > 0) stats.Add($"+{light.LastAppliedBuffAtkBonus} АТК");
                if (light.LastAppliedBuffDefBonus > 0) stats.Add($"+{light.LastAppliedBuffDefBonus} ЗАЩ");

                string statsText = stats.Any() ? $" ({string.Join(", ", stats)})" : "";
                details = $"поддержка: {DescribeUnit(realTarget)} [{light.LastAppliedBuffName}]{statsText}";
            }
            else
            {
                actionName = "СПОСОБНОСТЬ";

                int hpAfter = Math.Max(0, target.Health);
                int hpBefore = hpAfter + Math.Max(0, damage);

                details = $"{DescribeUnit(owner)} применил способность к {DescribeUnit(target)}  эффект:{damage} HP_цели:{hpBefore}->{hpAfter}";
            }

            if (damage == 0 && owner is BuffDecoratorBase removedBuff)
            {
                var baseUnit = Unwrap(owner);
                var removeMsg = $"{Timestamp()} СНЯТ БАФФ: {DescribeUnit(baseUnit)} потерял {removedBuff.BuffName}";
                EnqueueEvent(removeMsg);
                return;
            }

            var msg = $"{Timestamp()} {actionName}: {details}";
            EnqueueEvent(msg);
        }

        private void EnqueueEvent(string line)
        {
            var decorated = _currentRound > 0 ? $"[Раунд {_currentRound}] {line}" : line;

            _eventLog.Enqueue(decorated);
            while (_eventLog.Count > DefaultLogCapacity && _eventLog.TryDequeue(out _)) { }

            _roundEventLog.Enqueue(decorated);
        }

        private string DescribeUnit(IUnit unit)
        {
            var (army, index) = ResolveUnitLocation(unit);

            string armyLabel = army != null ? army.Name : "<неизвестная армия>";
            string positionLabel = GetPositionLabel(index);

            return $"{GetRealUnitName(unit)} ({armyLabel}, {positionLabel})";
        }

        private (IArmy? army, int index) ResolveUnitLocation(IUnit unit)
        {
            var armies = SafeGetArmies();
            if (armies == null)
                return (null, -1);

            foreach (var army in armies)
            {
                for (int i = 0; i < army.Units.Count; i++)
                {
                    var current = army.Units[i];
                    if (current == null)
                        continue;

                    if (UnitMatches(current, unit))
                        return (army, i);
                }
            }

            return (null, -1);
        }

        private static bool UnitMatches(IUnit left, IUnit right)
        {
            if (ReferenceEquals(left, right))
                return true;

            return ReferenceEquals(Unwrap(left), Unwrap(right));
        }

        private string GetPositionLabel(int index)
        {
            if (index < 0)
                return "позиция ?";

            var currentFormation = (_battlefield as Battlefield)?.CurrentFormation;

            return currentFormation switch
            {
                BridgeFormation => $"позиция {index + 1}",
                WideBridgeFormation => $"ряд {(index % 3) + 1}, место {(index / 3) + 1}",
                WallFormation => $"фронт {index + 1}",
                _ => $"позиция {index + 1}"
            };
        }

        private IReadOnlyList<IArmy>? SafeGetArmies()
        {
            try { return _armiesProvider.Invoke(); }
            catch { return null; }
        }

        private static string Timestamp() => DateTime.Now.ToString("HH:mm:ss");

        private static IUnit Unwrap(IUnit u)
        {
            while (u is IUnitWrapper wrapper)
            {
                u = wrapper.InnerUnit;
            }

            return u;
        }

        private static string GetRealUnitName(IUnit u)
        {
            if (u == null) return "<null>";

            while (u is project_war.Models.Interfaces.IUnitWrapper wrapper)
            {
                u = wrapper.InnerUnit;
            }
            return u?.GetType().Name ?? "<null>";
        }

        private static string ShortUnit(IUnit u)
        {
            if (u == null) return "<null>";
            return $"{GetRealUnitName(u)}(HP:{u.Health})";
        }

        public void Dispose()
        {
            try
            {
                _battlefield.OnUnitAttacked -= OnUnitAttacked;
                _battlefield.OnUnitDied -= OnUnitDied;
                _battlefield.OnSpecialAbilityUsed -= OnSpecialAbilityUsed;
            }
            catch { }
        }
    }
}