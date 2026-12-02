using System;
using System.IO;
using project_war.Models.Interfaces;
using project_war.Engine.Interfaces;
using System.Linq;

namespace project_war.Models.Observers
{
    /// <summary>
    /// Наблюдатель, логирующий исходящий и входящий урон в файл damage.log.
    /// Подписывается на события Battlefield.
    /// </summary>
    public class DamageLoggerObserver
    {
        private static readonly string LogDirectory = Path.Combine(GetProjectRoot(), "logs");
        private static readonly string LogFilePath = Path.Combine(LogDirectory, "damage.log");
        private readonly IArmy _armyA;
        private readonly IArmy _armyB;

        private static string GetProjectRoot()
        {
            try
            {
                var directory = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
                while (directory != null && directory.GetFiles("*.csproj").Length == 0)
                {
                    directory = directory.Parent;
                }
                return directory?.FullName ?? AppDomain.CurrentDomain.BaseDirectory;
            }
            catch
            {
                return AppDomain.CurrentDomain.BaseDirectory;
            }
        }

        public DamageLoggerObserver(IArmy armyA, IArmy armyB, IBattlefield battlefield)
        {
            _armyA = armyA ?? throw new ArgumentNullException(nameof(armyA));
            _armyB = armyB ?? throw new ArgumentNullException(nameof(armyB));
            
            if (battlefield == null) throw new ArgumentNullException(nameof(battlefield));
            
            battlefield.OnUnitAttacked += HandleUnitAttacked;
            battlefield.OnSpecialAbilityUsed += HandleSpecialAbilityUsed;
        }

        private void HandleUnitAttacked(IUnit attacker, IUnit target, int damage)
        {
            if (damage <= 0) return;
            LogAction("Атака", attacker, target, damage);
        }

        private void HandleSpecialAbilityUsed(IUnit attacker, IUnit target, int damage)
        {
            if (damage <= 0) return;
            
            string actionType = "Спец. атака (урон)";
            LogAction(actionType, attacker, target, damage);
        }

        private void LogAction(string actionName, IUnit attacker, IUnit target, int damage)
        {
            string attackerArmyName = GetArmyName(attacker);
            string targetArmyName = GetArmyName(target);

            string attackerName = attacker.GetType().Name;
            string targetName = target.GetType().Name;

            try
            {
                if (!Directory.Exists(LogDirectory))
                {
                    Directory.CreateDirectory(LogDirectory);
                }

                string logMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {actionName} | [{attackerArmyName}] {attackerName} -> [{targetArmyName}] {targetName} (Урон/Эффект: {damage}){Environment.NewLine}";
                File.AppendAllText(LogFilePath, logMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при записи в damage.log: {ex.Message}");
                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        private string GetArmyName(IUnit unit)
        {
            // Ищем юнит в армии A или B (включая проверку внутри декораторов)
            if (IsUnitInArmy(unit, _armyA)) return _armyA.Name;
            if (IsUnitInArmy(unit, _armyB)) return _armyB.Name;
            return "Неизвестная армия";
        }

        private bool IsUnitInArmy(IUnit unit, IArmy army)
        {
            // Сравниваем по ссылке, с учетом развертывания декораторов
            var unwrappedTarget = Unwrap(unit);
            foreach (var armyUnit in army.Units)
            {
                if (ReferenceEquals(Unwrap(armyUnit), unwrappedTarget))
                    return true;
            }
            return false;
        }

        private static IUnit Unwrap(IUnit u)
        {
            while (u is IUnitWrapper wrapper)
                u = wrapper.InnerUnit;
            return u;
        }
    }
}
