using System;
using System.Collections.Generic;
using System.Linq;
using project_war.Engine.Formations;
using project_war.Engine.Interfaces;
using project_war.Abilities.Interfaces;
using project_war.Models.Interfaces;
using project_war.Models.Units;
using project_war.Models.Buffs;
using project_war.Models;

namespace project_war.Engine
{
    /// <summary>
    /// Реализует логику одного боевого столкновения.
    /// Выбирает атакующего и цель, инициирует удар,
    /// отслеживает гибель юнитов и оповещает об этом через события.
    /// </summary>
    public class Battlefield : IBattlefield
    {
        /// <inheritdoc/>
        public event Action<IUnit, IUnit, int>? OnUnitAttacked;

        /// <inheritdoc/>
        public event Action<IUnit>? OnUnitDied;

        public event Action<IUnit, IUnit, int>? OnSpecialAbilityUsed;

        private readonly IArmy _armyA;
        private readonly IArmy _armyB;
        private readonly HashSet<IUnit> _deadUnitsNotified = new();

        private IBattleFormation _formation;

        public IBattleFormation CurrentFormation => _formation;

        public Battlefield(IArmy armyA, IArmy armyB, IBattleFormation? formation = null)
        {
            _armyA = armyA ?? throw new ArgumentNullException(nameof(armyA));
            _armyB = armyB ?? throw new ArgumentNullException(nameof(armyB));
            _formation = formation ?? new BridgeFormation();
        }

        public void SetFormation(IBattleFormation formation)
        {
            _formation = formation ?? throw new ArgumentNullException(nameof(formation));
        }

        /// <summary>
        /// Выполняет один полный раунд боя.
        /// 1. Атаки по фронтовым юнитам согласно текущему построению.
        /// 2. Активация способностей.
        /// 3. Удаление мёртвых юнитов.
        /// </summary>
        public void ResolveCombat()
        {
            if (!HasAliveUnits(_armyA) || !HasAliveUnits(_armyB))
            {
                CleanupDeadUnits();
                return;
            }

            var frontsA = _formation.GetFrontUnits(_armyA);
            var frontsB = _formation.GetFrontUnits(_armyB);

            int lanes = Math.Max(frontsA.Count, frontsB.Count);

            for (int lane = 0; lane < lanes; lane++)
            {
                var frontlineA = lane < frontsA.Count ? frontsA[lane] : null;
                var frontlineB = lane < frontsB.Count ? frontsB[lane] : null;

                // Атакует армия A по своему фронту в соответствующей линии.
                if (frontlineA != null && frontlineA.Health > 0 && frontlineB != null && frontlineB.Health > 0)
                {
                    int healthBefore = frontlineB.Health;
                    frontlineA.Hit(frontlineB);
                    int damageDealt = Math.Max(0, healthBefore - frontlineB.Health);
                    OnUnitAttacked?.Invoke(frontlineA, frontlineB, damageDealt);

                    if (damageDealt > 0)
                        TryBreakTopBuff(frontlineB);
                }

                if (!HasAliveUnits(_armyA) || !HasAliveUnits(_armyB))
                {
                    CleanupDeadUnits();
                    return;
                }

                // Контратака армии B в той же линии.
                if (frontlineB != null && frontlineB.Health > 0 && frontlineA != null && frontlineA.Health > 0)
                {
                    int healthBefore = frontlineA.Health;
                    frontlineB.Hit(frontlineA);
                    int damageDealt = Math.Max(0, healthBefore - frontlineA.Health);
                    OnUnitAttacked?.Invoke(frontlineB, frontlineA, damageDealt);

                    if (damageDealt > 0)
                        TryBreakTopBuff(frontlineA);
                }

                if (!HasAliveUnits(_armyA) || !HasAliveUnits(_armyB))
                {
                    CleanupDeadUnits();
                    return;
                }
            }

            // Способности активируются после ближнего боя.
            ActivateAbilities(_armyA, _armyB);

            CleanupDeadUnits();
        }

        /// <summary>
        /// Вспомогательная структура для отложенного применения урона.
        /// </summary>
        private struct PendingAbility
        {
            public IUnit Owner;      // Кто стреляет
            public IUnit Target;     // В кого
            public ISpecialAbility Ability; // Какая способность

            public PendingAbility(IUnit owner, IUnit target, ISpecialAbility ability)
            {
                Owner = owner;
                Target = target;
                Ability = ability;
            }
        }

        /// <summary>
        /// Активирует способности с двухфазным разрешением (одновременный выстрел).
        /// </summary>
        private void ActivateAbilities(IArmy attacker, IArmy defender)
        {
            var pendingActions = new List<PendingAbility>();

            // === ФАЗА 1: Сбор действий (все цели выбираются одновременно) ===
            CollectAbilities(attacker, defender, pendingActions);
            CollectAbilities(defender, attacker, pendingActions);

            var processedTargets = new HashSet<IUnit>();

            // === ФАЗА 2: Применение всех действий сразу ===
            foreach (var action in pendingActions)
            {
                if (action.Owner == null || action.Owner.Health <= 0)
                    continue;

                if (action.Target == null || action.Target.Health <= 0)
                    continue;

                var unwrappedOwner = Unwrap(action.Owner);

                int healthBefore = action.Target.Health;
                action.Ability.PerformAbility(unwrappedOwner, action.Target);

                // Если это маг и он создал клона — добавляем в армию
                if (unwrappedOwner is Wizard wizard)
                {
                    int damageDealt = wizard.LastCreatedClone != null ? 0 : -1;
                    OnSpecialAbilityUsed?.Invoke(action.Owner, action.Target, damageDealt);

                    if (wizard.LastCreatedClone != null)
                    {
                        IArmy ownerArmy = _armyA.Units.Contains(action.Owner) ? _armyA : _armyB;
                        wizard.PlaceCloneInArmy(ownerArmy, wizard.LastCreatedClone, action.Owner);
                    }
                }
                else
                {
                    // Если это лёгкий пехотинец и он надел бафф — заменяем ссылку в армии
                    if (unwrappedOwner is LightInfantry lightInf && lightInf.LastDecoratedUnit != null)
                    {
                        ReplaceUnitInArmy(action.Target, lightInf.LastDecoratedUnit);
                        lightInf.LastDecoratedUnit = null;
                    }

                    int damageDealt = healthBefore - action.Target.Health;
                    OnSpecialAbilityUsed?.Invoke(action.Owner, action.Target, damageDealt);

                    if (damageDealt > 0 && processedTargets.Add(action.Target))
                    {
                        TryBreakTopBuff(action.Target);
                    }
                }
            }
        }

        /// <summary>
        /// Собирает способности для отложенного применения.
        /// </summary>
        private void CollectAbilities(IArmy attacker, IArmy defender, List<PendingAbility> pending)
        {
            for (int i = 0; i < attacker.Units.Count; i++)
            {
                var unit = attacker.Units[i];

                if (unit.Health <= 0)
                    continue;

                if (!_formation.CanUseSpecialAbility(unit, attacker, defender))
                    continue;

                var realUnit = Unwrap(unit);

                if (realUnit is Archer archer)
                {
                    int remainingRange = archer.Range - i;
                    if (remainingRange < 0)
                        continue;

                    int maxIndex = Math.Min(remainingRange, defender.Units.Count - 1);
                    if (maxIndex < 0)
                        continue;

                    var candidates = defender.Units
                        .Select((u, idx) => new { Unit = u, Index = idx })
                        .Where(x => x.Index >= 0
                                    && x.Index <= maxIndex
                                    && x.Unit != null
                                    && x.Unit.Health > 0)
                        .ToList();

                    if (candidates.Count == 0)
                        continue;

                    int chosen = Random.Shared.Next(0, candidates.Count);
                    var targetInfo = candidates[chosen];

                    pending.Add(new PendingAbility(unit, targetInfo.Unit, archer));
                }

                if (realUnit is Healer healer)
                {
                    var healTarget = healer.FindBestHealTarget(i, attacker);
                    if (healTarget != null)
                    {
                        pending.Add(new PendingAbility(unit, healTarget, healer));
                    }
                }

                if (realUnit is Wizard wizard)
                {
                    var cloneTarget = wizard.FindBestCloneTarget(i, attacker);
                    if (cloneTarget != null)
                    {
                        pending.Add(new PendingAbility(unit, cloneTarget, wizard));
                    }
                }

                if (realUnit is LightInfantry light)
                {
                    HeavyInfantry? heavyReal = null;
                    IUnit? heavyWrapped = null;

                    // Проверяем соседа слева (индекс i-1)
                    if (i > 0)
                    {
                        var wrappedLeft = attacker.Units[i - 1];
                        if (wrappedLeft.Health > 0 && Unwrap(wrappedLeft) is HeavyInfantry hLeft)
                        {
                            heavyReal = hLeft;
                            heavyWrapped = wrappedLeft;
                        }
                    }

                    // Проверяем соседа справа (индекс i+1), если слева не нашли
                    if (heavyWrapped == null && i < attacker.Units.Count - 1)
                    {
                        var wrappedRight = attacker.Units[i + 1];
                        if (wrappedRight.Health > 0 && Unwrap(wrappedRight) is HeavyInfantry hRight)
                        {
                            heavyReal = hRight;
                            heavyWrapped = wrappedRight;
                        }
                    }

                    if (heavyWrapped != null)
                    {
                        pending.Add(new PendingAbility(unit, heavyWrapped, light));
                    }
                }
            }
        }

        private static IUnit Unwrap(IUnit u)
        {
            while (u is IUnitWrapper wrapper)
                u = wrapper.InnerUnit;
            return u;
        }

        /// <summary>
        /// Удаляет мёртвых юнитов из обеих армий и оповещает о смерти.
        /// </summary>
        private void CleanupDeadUnits()
        {
            RemoveDeadFromArmy(_armyA);
            RemoveDeadFromArmy(_armyB);
        }

        private void RemoveDeadFromArmy(IArmy army)
        {
            var dead = army.Units.Where(u => u.Health <= 0).ToList();
            foreach (var unit in dead)
            {
                if (_deadUnitsNotified.Add(unit))
                {
                    OnUnitDied?.Invoke(unit);
                }

                _formation.OnUnitDied(unit, army);
                army.RemoveUnit(unit);
            }
        }

        /// <summary>
        /// Проверяет, есть ли в армии хотя бы один живой юнит.
        /// </summary>
        private static bool HasAliveUnits(IArmy army)
        {
            return army.Units.Any(u => u.Health > 0);
        }

        /// <summary>
        /// Заменяет ссылку на юнит в армии на его декорированную версию.
        /// Использует только существующие методы IArmy (RemoveUnit + InsertUnitBefore).
        /// </summary>
        private void ReplaceUnitInArmy(IUnit oldUnit, IUnit newUnit)
        {
            if (oldUnit == null || newUnit == null) return;

            if (TryReplaceIn(_armyA, oldUnit, newUnit)) return;
            TryReplaceIn(_armyB, oldUnit, newUnit);

            static bool TryReplaceIn(IArmy army, IUnit oldUnit, IUnit newUnit)
            {
                int index = -1;
                for (int i = 0; i < army.Units.Count; i++)
                {
                    if (ReferenceEquals(army.Units[i], oldUnit))
                    {
                        index = i;
                        break;
                    }
                }

                if (index < 0) return false;

                army.RemoveUnit(oldUnit);

                if (index >= army.Units.Count) army.AddUnit(newUnit);
                else army.InsertUnitBefore(army.Units[index], newUnit);

                return true;
            }
        }

        /// <summary>
        /// Проверяет внешний декоратор цели. Если сработал шанс снятия → заменяет ссылку в армии.
        /// Вызывается ТОЛЬКО после успешного нанесения урона.
        /// </summary>
        private void TryBreakTopBuff(IUnit target)
        {
            if (target is BuffDecoratorBase topBuff && Random.Shared.NextDouble() < topBuff.RemoveChance)
            {
                ReplaceUnitInArmy(target, topBuff.InnerUnit);
                OnSpecialAbilityUsed?.Invoke(target, target, 0);
            }
        }
    }
}