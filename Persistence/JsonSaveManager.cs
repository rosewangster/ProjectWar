using project_war.Persistence.Interfaces;
using project_war.Models.Interfaces;
using project_war.Models;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.IO;
using System.Collections.Generic;
using System;
using System.Linq;
using project_war.Models.Buffs;
using project_war.Models.Units;

namespace project_war.Persistence
{
    /// <summary>
    /// JSON-реализация IGameSaveManager для сохранения и загрузки игры.
    /// Поддерживает сохранение:
    /// - двух армий,
    /// - номера раунда,
    /// - типа построения,
    /// - цепочки баффов/декораторов у юнитов.
    /// </summary>
    public class JsonSaveManager : IGameSaveManager
    {
        private const string DefaultFormationType = "BridgeFormation";

        private readonly JsonSerializerOptions _jsonOptions;
        private readonly IArmyFactory _armyFactory;
        private readonly IUnitFactory _unitFactory;

        /// <summary>
        /// Конструктор, инициализирующий настройки JSON и зависимости фабрик.
        /// </summary>
        public JsonSaveManager(IArmyFactory armyFactory, IUnitFactory unitFactory)
        {
            _armyFactory = armyFactory ?? throw new ArgumentNullException(nameof(armyFactory));
            _unitFactory = unitFactory ?? throw new ArgumentNullException(nameof(unitFactory));

            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };
        }

        /// <summary>
        /// Сохраняет состояние двух армий и номер раунда в JSON файл.
        /// Для совместимости с существующим кодом построение сохраняется как "BridgeFormation".
        /// </summary>
        public void SaveGameState(IArmy army1, IArmy army2, int roundNumber, string filePath)
        {
            SaveGameState(army1, army2, roundNumber, DefaultFormationType, filePath);
        }

        /// <summary>
        /// Перегрузка: сохраняет состояние двух армий, номер раунда и тип построения в JSON файл.
        /// </summary>
        public void SaveGameState(IArmy army1, IArmy army2, int roundNumber, string formationType, string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Путь к файлу не может быть пустым", nameof(filePath));

            try
            {
                string jsonString = SerializeGameState(army1, army2, roundNumber, formationType);

                string? directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.WriteAllText(filePath, jsonString);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Не удалось сохранить игру в {filePath}: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Сериализует текущее состояние игры в строку (для снимков памяти).
        /// </summary>
        public string SerializeGameState(IArmy army1, IArmy army2, int roundNumber, string formationType)
        {
            if (army1 == null) throw new ArgumentNullException(nameof(army1));
            if (army2 == null) throw new ArgumentNullException(nameof(army2));

            string normalizedFormationType = NormalizeFormationType(formationType);

            var saveData = new
            {
                Army1 = ConvertArmyToSerializable(army1),
                Army2 = ConvertArmyToSerializable(army2),
                RoundNumber = roundNumber,
                FormationType = normalizedFormationType,
                SaveDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            return JsonSerializer.Serialize(saveData, _jsonOptions);
        }

        /// <summary>
        /// Загружает состояние двух армий, номер раунда и тип построения из JSON файла.
        /// </summary>
        public (IArmy army1, IArmy army2, int roundNumber, string formationType) LoadGameState(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Путь к файлу не может быть пустым", nameof(filePath));

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Файл сохранения не найден: {filePath}");

            try
            {
                string jsonString = File.ReadAllText(filePath);
                return DeserializeGameState(jsonString);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Не удалось загрузить игру из {filePath}: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Десериализует состояние игры из строки (для снимков памяти).
        /// </summary>
        public (IArmy army1, IArmy army2, int roundNumber, string formationType) DeserializeGameState(string stateData)
        {
            if (string.IsNullOrWhiteSpace(stateData))
                throw new ArgumentException("Данные состояния не могут быть пустыми", nameof(stateData));

            using JsonDocument document = JsonDocument.Parse(stateData);
            JsonElement root = document.RootElement;

            IArmy army1 = ExtractArmyFromJson(root.GetProperty("Army1"));
            IArmy army2 = ExtractArmyFromJson(root.GetProperty("Army2"));

            int roundNumber = 0;
            if (TryGetPropertyCaseInsensitive(root, "RoundNumber", out var roundElement)
                && roundElement.ValueKind == JsonValueKind.Number
                && roundElement.TryGetInt32(out var parsedRound))
            {
                roundNumber = parsedRound;
            }

            string formationType = DefaultFormationType;
            if (TryGetPropertyCaseInsensitive(root, "FormationType", out var formationElement)
                && formationElement.ValueKind == JsonValueKind.String)
            {
                formationType = NormalizeFormationType(formationElement.GetString());
            }

            return (army1, army2, roundNumber, formationType);
        }

        /// <summary>
        /// Преобразует IArmy в сериализуемый объект.
        /// Сохраняет реальный тип юнита и цепочку баффов/декораторов.
        /// </summary>
        private static object ConvertArmyToSerializable(IArmy army)
        {
            var units = new List<object>();

            foreach (var unit in army.Units)
            {
                var buffNames = new List<string>();

                IUnit current = unit;
                while (current is IUnitWrapper wrapper)
                {
                    if (current is BuffDecoratorBase buff)
                    {
                        buffNames.Add(buff.BuffName);
                    }

                    current = wrapper.InnerUnit;
                }

                string realTypeName = current.GetType().Name;

                units.Add(new
                {
                    unit.Health,
                    unit.AttackDamage,
                    unit.Defense,
                    unit.Cost,
                    Type = realTypeName,
                    IsAlive = unit.Health > 0,
                    Buffs = buffNames
                });
            }

            return new
            {
                army.Name,
                Units = units,
                TotalCost = army.Units.Sum(u => u.Cost)
            };
        }

        /// <summary>
        /// Восстанавливает армию из JSON элемента.
        /// </summary>
        private IArmy ExtractArmyFromJson(JsonElement armyElement)
        {
            if (!TryGetPropertyCaseInsensitive(armyElement, "Name", out var nameElement))
            {
                nameElement = default;
            }

            string armyName = nameElement.ValueKind == JsonValueKind.String
                ? nameElement.GetString() ?? "Restored Army"
                : "Restored Army";

            IArmy army = _armyFactory.CreateEmptyArmy(armyName);

            if (TryGetPropertyCaseInsensitive(armyElement, "Units", out JsonElement unitsElement)
                && unitsElement.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement unitElement in unitsElement.EnumerateArray())
                {
                    string type = GetStringCaseInsensitive(unitElement, "Type") ?? "Unknown";
                    int health = GetIntCaseInsensitive(unitElement, "Health", defaultValue: 0);
                    bool isAlive = GetBoolCaseInsensitive(unitElement, "IsAlive", defaultValue: true);

                    List<string>? buffNames = null;
                    if (TryGetPropertyCaseInsensitive(unitElement, "Buffs", out JsonElement buffsEl)
                        && buffsEl.ValueKind == JsonValueKind.Array)
                    {
                        buffNames = new List<string>();
                        foreach (var b in buffsEl.EnumerateArray())
                        {
                            if (b.ValueKind == JsonValueKind.String)
                                buffNames.Add(b.GetString()!);
                        }
                    }

                    if (isAlive)
                    {
                        IUnit unit = CreateUnit(type, health, buffNames);
                        army.AddUnit(unit);
                    }
                }
            }

            return army;
        }

        private static bool TryGetPropertyCaseInsensitive(JsonElement element, string name, out JsonElement value)
        {
            if (element.TryGetProperty(name, out value))
            {
                return true;
            }

            foreach (var prop in element.EnumerateObject())
            {
                if (string.Equals(prop.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    value = prop.Value;
                    return true;
                }
            }

            value = default;
            return false;
        }

        private static string? GetStringCaseInsensitive(JsonElement element, string name)
        {
            return TryGetPropertyCaseInsensitive(element, name, out var value) && value.ValueKind == JsonValueKind.String
                ? value.GetString()
                : null;
        }

        private static int GetIntCaseInsensitive(JsonElement element, string name, int defaultValue)
        {
            if (TryGetPropertyCaseInsensitive(element, name, out var value) && value.ValueKind == JsonValueKind.Number)
            {
                if (value.TryGetInt32(out int result))
                {
                    return result;
                }
            }

            return defaultValue;
        }

        private static bool GetBoolCaseInsensitive(JsonElement element, string name, bool defaultValue)
        {
            if (TryGetPropertyCaseInsensitive(element, name, out var value) &&
                (value.ValueKind == JsonValueKind.True || value.ValueKind == JsonValueKind.False))
            {
                return value.GetBoolean();
            }

            return defaultValue;
        }

        private IUnit CreateUnit(string type, int health, IEnumerable<string>? buffNames)
        {
            string fullTypeName = $"project_war.Models.Units.{type}, project_war";
            Type? unitType = Type.GetType(fullTypeName);
            if (unitType == null)
            {
                throw new InvalidOperationException($"Неизвестный тип юнита: {type}");
            }

            IUnit unit = _unitFactory.Create(unitType);
            unit.Health = health;

            if (buffNames != null)
            {
                foreach (var name in buffNames.Reverse())
                {
                    unit = CreateBuff(name, unit);
                }
            }

            return unit;
        }

        /// <summary>
        /// Создаёт экземпляр баффа по имени класса.
        /// </summary>
        private IUnit CreateBuff(string buffName, IUnit unitToWrap) => buffName switch
        {
            "Щит" => new ShieldBuff(unitToWrap),
            "Шлем" => new HelmBuff(unitToWrap),
            "Конь" => new HorseBuff(unitToWrap),
            "Копьё" => new SpearBuff(unitToWrap),
            _ => unitToWrap
        };

        private static string NormalizeFormationType(string? formationType)
        {
            if (string.IsNullOrWhiteSpace(formationType))
                return DefaultFormationType;

            return formationType.Trim();
        }
    }
}