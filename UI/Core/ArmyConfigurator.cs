using System;
using System.Collections.Generic;
using project_war.Engine.Interfaces;
using project_war.Models.Interfaces;

namespace project_war.UI.Core
{
    /// <summary>
    /// Консольный модуль для интерактивного создания и настройки армий пользователем.
    /// </summary>
    public class ArmyConfigurator
    {
        private readonly IGameService _gameService;

        /// <summary>
        /// Инициализирует конфигуратор армий.
        /// </summary>
        /// <param name="gameService">Сервис для делегирования создания армий фабрикам.</param>
        public ArmyConfigurator(IGameService gameService)
        {
            _gameService = gameService ?? throw new ArgumentNullException(nameof(gameService));
        }

        /// <summary>
        /// Запускает пошаговый диалог настройки одной армии.
        /// Позволяет выбрать имя, бюджет и режим создания (случайный или ручной).
        /// </summary>
        /// <param name="armyLabel">Пользовательское название армии по умолчанию (например, 'Армия А').</param>
        /// <returns>Сконфигурированную армию (IArmy).</returns>
        public IArmy CreateOneArmy(string armyLabel)
        {
            Console.WriteLine();
            Console.WriteLine($"--- Настройка {armyLabel} ---");

            int budget = ReadArmySize($"Введите бюджет для {armyLabel} (по умолчанию 500): ", 500);

            Console.Write($"Введите имя {armyLabel} (Enter = имя по умолчанию '{armyLabel}'): ");
            var nameInput = Console.ReadLine();
            var finalName = string.IsNullOrWhiteSpace(nameInput) ? armyLabel : nameInput.Trim();

            Console.Write($"Способ создания для {armyLabel}: (r)andom или (m)anual? [r/m] (по умолчанию r): ");
            var modeInput = Console.ReadLine();
            var mode = string.IsNullOrWhiteSpace(modeInput) ? "r" : modeInput.Trim().ToLowerInvariant();

            if (mode == "m" || mode == "manual")
            {
                return BuildManualArmy(armyLabel, budget, finalName);
            }

            return _gameService.CreateRandomArmy(budget, finalName);
        }

        /// <summary>
        /// Запускает диалоговое меню для ручного набора типов юнитов.
        /// </summary>
        /// <param name="armyLabel">Отображаемое имя армии.</param>
        /// <param name="budget">Бюджет в очках стоимости, доступный для набора.</param>
        /// <param name="desiredName">Имя армии.</param>
        /// <returns>Рукотворно собранная армия.</returns>
        private IArmy BuildManualArmy(string armyLabel, int budget, string desiredName)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine();
                    Console.WriteLine($"Настройка {armyLabel}. Бюджет: {budget} очков.");
                    Console.WriteLine("Укажите количество юнитов каждого типа.");
                    Console.WriteLine("Оставьте ввод пустым, чтобы указать 0.");

                    int light = ReadNonNegativeInt("Лёгкая пехота(25): ");
                    int heavy = ReadNonNegativeInt("Тяжёлая пехота(50): ");
                    int archers = ReadNonNegativeInt("Лучники(40): ");
                    int healers = ReadNonNegativeInt("Хилеры(60): ");
                    int wizards = ReadNonNegativeInt("Маги(60): ");
                    int gulyay = ReadNonNegativeInt("Гуляй-город(50): ");

                    var dict = new Dictionary<Type, int>
                    {
                        { typeof(project_war.Models.Units.LightInfantry), light },
                        { typeof(project_war.Models.Units.HeavyInfantry), heavy },
                        { typeof(project_war.Models.Units.Archer), archers },
                        { typeof(project_war.Models.Units.Healer), healers },
                        { typeof(project_war.Models.Units.Wizard), wizards },
                        { typeof(project_war.Models.Units.GulyayGorod), gulyay }
                    };

                    var army = _gameService.CreateManualArmy(budget, desiredName, dict);

                    Console.WriteLine($"{armyLabel} \"{army.Name}\" успешно собрана. Юнитов: {army.Units.Count}");
                    return army;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при сборке армии: {ex.Message}");
                    Console.WriteLine("Попробуйте снова.");
                }
            }
        }

        private static int ReadArmySize(string prompt, int defaultValue)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input)) return defaultValue;
                if (int.TryParse(input, out int value) && value > 0 && value <= 10000) return value;
                Console.WriteLine("Введите целое число от 1 до 10000 или оставьте строку пустой для значения по умолчанию.");
            }
        }

        private static int ReadNonNegativeInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input)) return 0;
                if (int.TryParse(input, out int value) && value >= 0) return value;
                Console.WriteLine("Введите целое число 0 или больше, либо оставьте строку пустой.");
            }
        }
    }
}
