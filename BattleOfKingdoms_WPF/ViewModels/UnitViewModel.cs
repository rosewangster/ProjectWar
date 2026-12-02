using System;
using System.Collections.Generic;
using System.Linq;
using project_war.Models.Interfaces;
using project_war.Models.Buffs;

namespace BattleOfKingdoms.ViewModels
{
    /// <summary>
    /// Observable-обёртка над IUnit для привязки в WPF.
    /// Синхронизирует здоровье, баффы и состояние смерти через события IUnit.
    /// </summary>
    public class UnitViewModel : BaseViewModel, IDisposable
    {
        private readonly IUnit _unit;
        private bool _disposed;

        public UnitViewModel(IUnit unit, int slotIndex, bool isArmyA)
        {
            _unit = unit ?? throw new ArgumentNullException(nameof(unit));
            SlotIndex = slotIndex;
            IsArmyA   = isArmyA;
            SyncFromUnit();

            _unit.OnHealthChanged += OnHealthChanged;
            _unit.OnDied          += OnDied;
        }

        // ── Идентификация ─────────────────────────────────────────────────
        public IUnit RawUnit    => _unit;
        public int   SlotIndex  { get; }
        public bool  IsArmyA    { get; }

        // ── Стата (сбрасываются в SyncFromUnit) ──────────────────────────
        private string _name = "";
        private int    _health;
        private int    _maxHealth;
        private int    _attackDamage;
        private int    _defense;
        private int    _cost;
        private bool   _isDead;
        private bool   _isActive;       // Подсвечен (ход активной армии)
        private bool   _isDamaged;      // Мигание при получении урона
        private bool   _isHealed;       // Мигание при лечении
        private List<string> _buffNames = new();

        public string Name          { get => _name;         private set => Set(ref _name, value); }
        public int    Health        { get => _health;       private set => Set(ref _health, value); }
        public int    MaxHealth     { get => _maxHealth;    private set => Set(ref _maxHealth, value); }
        public int    AttackDamage  { get => _attackDamage; private set => Set(ref _attackDamage, value); }
        public int    Defense       { get => _defense;      private set => Set(ref _defense, value); }
        public int    Cost          { get => _cost;         private set => Set(ref _cost, value); }
        public bool   IsDead        { get => _isDead;       private set => Set(ref _isDead, value); }
        public bool   IsActive      { get => _isActive;     set => Set(ref _isActive, value); }
        public bool   IsDamaged     { get => _isDamaged;    set => Set(ref _isDamaged, value); }
        public bool   IsHealed      { get => _isHealed;     set => Set(ref _isHealed, value); }

        public List<string> BuffNames
        {
            get => _buffNames;
            private set => Set(ref _buffNames, value);
        }

        public double HpRatio => MaxHealth > 0 ? Math.Clamp((double)Health / MaxHealth, 0, 1) : 0;
        public string BuffTag => BuffNames.Any()
            ? string.Join(" ", BuffNames.Select(b => b switch
            {
                "Щит"    => "Щ",
                "Шлем"   => "Ш",
                "Конь"   => "К",
                "Копьё"  => "К",
                _        => b[..Math.Min(b.Length,2)]
            }))
            : "";

        public bool HasBuffs => BuffNames.Any();


        // ── Внешний триггер анимаций (из BattleViewModel) ─────────────────
        public void TriggerDamage() { IsDamaged = true; }
        public void TriggerHeal()   { IsHealed  = true; }

        // ── Обновление из движка ──────────────────────────────────────────
        public void Refresh()
        {
            SyncFromUnit();
            OnPropertyChanged(nameof(HpRatio));
            OnPropertyChanged(nameof(BuffTag));
            OnPropertyChanged(nameof(HasBuffs));
        }

        private void SyncFromUnit()
        {
            // Разворачиваем декораторы для получения реального имени и типа
            IUnit real = _unit;
            while (real is IUnitWrapper w) real = w.InnerUnit;

            Name        = GetDisplayName(real);
            MaxHealth   = GetBaseMaxHp(real);
            Health      = _unit.Health;
            // _unit.AttackDamage — для забаффленного юнита возвращает buffed ATK (через декоратор)
            AttackDamage= _unit.AttackDamage;
            Defense     = _unit.Defense;
            Cost        = _unit.Cost;
            IsDead      = _unit.Health <= 0;
            BuffNames   = CollectBuffNames(_unit);
        }

        private static string GetDisplayName(IUnit unit) => unit.GetType().Name switch
        {
            "HeavyInfantry" => "Тяжёлый пехотинец",
            "LightInfantry" => "Лёгкий пехотинец",
            "Archer"        => "Лучник",
            "Healer"        => "Целитель",
            "Wizard"        => "Маг",
            "GulyayGorod"   => "Гуляй-город",
            var n           => n
        };

        /// <summary>
        /// Максимальное HP юнита. Wizard = 60 (матчит таблицу Healer.GetMaxHealth,
        /// иначе HP-бар показывал бы >100% после лечения).
        /// </summary>
        private static int GetBaseMaxHp(IUnit unit) => unit.GetType().Name switch
        {
            "HeavyInfantry" => 120,
            "LightInfantry" => 60,
            "Archer"        => 50,
            "Healer"        => 60,
            "Wizard"        => 50,  
            "GulyayGorod"   => 200,
            _               => 100
        };

        private static List<string> CollectBuffNames(IUnit unit)
        {
            var names = new List<string>();
            IUnit cur = unit;
            while (cur is IUnitWrapper w)
            {
                if (cur is BuffDecoratorBase buff)
                    names.Add(buff.BuffName);
                cur = w.InnerUnit;
            }
            return names;
        }

        // ── Обработчики событий IUnit ─────────────────────────────────────
        private void OnHealthChanged(IUnit u, int delta)
        {
            System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                Health = _unit.Health;
                IsDead = _unit.Health <= 0;
                BuffNames = CollectBuffNames(_unit);
                OnPropertyChanged(nameof(HpRatio));
                OnPropertyChanged(nameof(BuffTag));
                OnPropertyChanged(nameof(HasBuffs));

                if (delta < 0) { IsDamaged = true; }
                else if (delta > 0) { IsHealed = true; }
            });
        }

        private void OnDied(IUnit u)
        {
            System.Windows.Application.Current.Dispatcher.BeginInvoke(() =>
            {
                IsDead = true;
                Health = 0;
                OnPropertyChanged(nameof(HpRatio));
            });
        }

        // ── IDisposable ────────────────────────────────────────────────────
        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _unit.OnHealthChanged -= OnHealthChanged;
            _unit.OnDied          -= OnDied;
        }
    }
}
