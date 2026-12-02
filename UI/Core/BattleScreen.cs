using System;
using System.Collections.Generic;
using System.Linq;
using project_war.Engine;
using project_war.Engine.Interfaces;
using project_war.Engine.Logging;
using project_war.Models.Interfaces;
using project_war.Models.Utils;
using project_war.Models.Units;
using project_war.Models.Buffs;
using project_war.Engine.Formations;

namespace project_war.UI.Core
{
    public class BattleScreen : IDisposable
    {
        private readonly IBattlefield _battlefield;
        private readonly Func<IReadOnlyList<IArmy>> _armiesProvider;
        private readonly Action<int>? _saveCallback;
        private readonly BattleLogger _logger;
        private readonly IGameService _gameService;
        private readonly project_war.UI.Commands.CommandInvoker _commandInvoker;

        private int _roundNumber;
        private bool _isRunning;

        public BattleScreen(IGameService gameService, IBattlefield battlefield, Func<IReadOnlyList<IArmy>> armiesProvider, int initialRound, Action<int>? saveCallback)
        {
            _gameService = gameService ?? throw new ArgumentNullException(nameof(gameService));
            _commandInvoker = new project_war.UI.Commands.CommandInvoker();
            _battlefield = battlefield ?? throw new ArgumentNullException(nameof(battlefield));
            _armiesProvider = armiesProvider ?? throw new ArgumentNullException(nameof(armiesProvider));
            _roundNumber = initialRound;
            _saveCallback = saveCallback;
            _logger = new BattleLogger(battlefield, armiesProvider, initialRound);
        }

        public void Run()
        {
            _isRunning = true;

            var armies = SafeGetArmies();
            if (armies == null || armies.Count < 2)
            {
                Console.WriteLine("Недостаточно армий для битвы.");
                return;
            }

            var army1 = armies[0];
            var army2 = armies[1];

            while (_isRunning)
            {
                try
                {
                    armies = SafeGetArmies();
                    bool gameOver = armies != null && !AreMultipleArmiesAlive();

                    if (gameOver)
                    {
                        if (armies != null) 
                        {
                            bool shouldExit = ShowGameOverScreen(armies);
                            if (!shouldExit)
                            {
                                continue; // Вернуться в игровой цикл, так как сделали Undo
                            }
                        }
                        _isRunning = false;
                        continue;
                    }

                    RenderState();
                    PrintMenu();
                    Console.Write("Ваш выбор: ");
                    var key = Console.ReadKey(intercept: true);
                    Console.WriteLine();

                    switch (key.Key)
                    {
                        case ConsoleKey.D1:
                        case ConsoleKey.NumPad1:
                            _commandInvoker.ExecuteCommand(new project_war.UI.Commands.ExecuteStepCommand(_gameService, _battlefield, army1, army2, ExecuteStep, () => _roundNumber, SetRoundAndFormation));
                            break;
                        case ConsoleKey.D2:
                        case ConsoleKey.NumPad2:
                            _commandInvoker.ExecuteCommand(new project_war.UI.Commands.AutoBattleCommand(_gameService, _battlefield, army1, army2, ExecuteRunUntilEnd, () => _roundNumber, SetRoundAndFormation));
                            break;
                        case ConsoleKey.D3:
                        case ConsoleKey.NumPad3:
                            _commandInvoker.ExecuteCommand(new project_war.UI.Commands.GenericActionCommand(PrintFullLog));
                            break;
                        case ConsoleKey.D4:
                        case ConsoleKey.NumPad4:
                            _commandInvoker.ExecuteCommand(new project_war.UI.Commands.GenericActionCommand(ExecuteSave));
                            break;
                        case ConsoleKey.D5:
                        case ConsoleKey.NumPad5:
                            ExecuteChangeFormation();
                            break;
                        case ConsoleKey.D6:
                        case ConsoleKey.NumPad6:
                        case ConsoleKey.Escape:
                            _commandInvoker.ExecuteCommand(new project_war.UI.Commands.GenericActionCommand(() => _isRunning = false));
                            break;
                        case ConsoleKey.D7:
                        case ConsoleKey.NumPad7:
                            _commandInvoker.Undo();
                            break;
                        case ConsoleKey.D8:
                        case ConsoleKey.NumPad8:
                            _commandInvoker.Redo();
                            break;
                        default:
                            Console.WriteLine("Неизвестный пункт меню. Нажмите цифру от 1 до 8.");
                            Pause();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    ConsoleHelpers.WriteLineColored($"Ошибка: {ex.Message}", ConsoleColor.Red);
                    Pause();
                }
            }
        }

        private void SetRoundAndFormation(int round, string formationType)
        {
            _roundNumber = round;
            _logger.SetRound(round);

            IBattleFormation formation = formationType switch
            {
                "WideBridgeFormation" => new WideBridgeFormation(),
                "WallFormation" => new WallFormation(),
                _ => new BridgeFormation()
            };
            _battlefield.SetFormation(formation);
        }

        private void ExecuteStep()
        {
            _logger.ClearRoundEvents();
            _roundNumber++;
            _logger.SetRound(_roundNumber);
            _battlefield.ResolveCombat();
        }

        private void ExecuteRunUntilEnd()
        {
            var armies = SafeGetArmies();
            if (armies == null || armies.Count == 0)
            {
                Console.WriteLine("Нет доступных армий для запуска битвы.");
                return;
            }

            while (AreMultipleArmiesAlive())
            {
                ExecuteStep();
            }

            Console.WriteLine("Битва завершена.");
            Pause();
        }

        private void ExecuteSave()
        {
            if (_saveCallback == null)
            {
                Console.WriteLine("Сохранение недоступно в этом режиме.");
                Pause();
                return;
            }

            try
            {
                _saveCallback.Invoke(_roundNumber);
                Console.WriteLine($"Игра сохранена. Текущий раунд: {_roundNumber}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Не удалось сохранить: {ex.Message}");
            }
            Pause();
        }

        private void ExecuteChangeFormation()
        {
            ConsoleHelpers.WriteCenteredHeader("Смена построения");
            Console.WriteLine();

            Console.WriteLine("  1 - Узкий мост");
            Console.WriteLine("  2 - Широкий мост (3 бойца)");
            Console.WriteLine("  3 - Стенка на стенку");
            Console.WriteLine("  4 - Отмена");
            Console.WriteLine();
            Console.Write("Ваш выбор: ");

            var key = Console.ReadKey(intercept: true);
            Console.WriteLine();

            if (key.Key == ConsoleKey.D4 || key.Key == ConsoleKey.NumPad4 || key.Key == ConsoleKey.Escape)
                return;

            IBattleFormation formation = key.Key switch
            {
                ConsoleKey.D2 or ConsoleKey.NumPad2 => new WideBridgeFormation(),
                ConsoleKey.D3 or ConsoleKey.NumPad3 => new WallFormation(),
                _ => new BridgeFormation()
            };

            var command = new project_war.UI.Commands.ChangeFormationCommand(_battlefield, formation);
            _commandInvoker.ExecuteCommand(command);

            Console.WriteLine($"Построение изменено на: {formation.DisplayName}");
            Pause();
        }

        private void RenderState()
        {
            PrintHeaderSmall();

            Console.WriteLine($"Текущий раунд: {_roundNumber}");

            Console.WriteLine($"Текущее построение: {_battlefield.CurrentFormation.DisplayName}");

            Console.WriteLine();

            var armies = SafeGetArmies();
            if (armies == null || armies.Count == 0)
            {
                Console.WriteLine("Армий для отображения нет. Завершите бой.");
                Console.WriteLine();
                PrintCommandsShort();
                return;
            }

            foreach (var army in armies)
            {
                Console.WriteLine($"Армия: {army.Name} (юнитов: {army.Units.Count}){(army.IsDefeated ? " [ПОРАЖЕНИЕ]" : string.Empty)}");

                for (var i = 0; i < army.Units.Count; i++)
                {
                    var u = army.Units[i];

                    int displayAttack = u.AttackDamage;
                    int displayDefense = u.Defense;

                    var buffNames = new List<string>();
                    IUnit current = u;
                    while (current is IUnitWrapper wrapper)
                    {
                        if (current.GetType().Namespace?.Contains("Buffs") == true)
                        {
                            if (current is BuffDecoratorBase buff)
                                buffNames.Add(buff.BuffName);
                        }

                        current = wrapper.InnerUnit;
                    }

                    string tag = buffNames.Any() ? $" [{string.Join(", ", buffNames)}]" : "";
                    string slotLabel = GetFormationSlotLabel(_battlefield, i);

                    var line = ConsoleHelpers.FormatUnitLine(i, GetRealUnitName(u), u.Health, displayAttack, displayDefense, u.Cost);
                    Console.WriteLine(line + " " + slotLabel + tag);
                }

                Console.WriteLine();
                PrintFormationScheme(army);
                Console.WriteLine();
            }

            PrintRoundEvents();
        }

        private void PrintFormationScheme(IArmy army)
        {
            if (_battlefield is not Battlefield battlefield)
                return;

            Console.WriteLine("Схема построения:");

            switch (battlefield.CurrentFormation)
            {
                case BridgeFormation:
                    Console.Write("  ");
                    for (int i = 0; i < army.Units.Count; i++)
                    {
                        Console.Write($"[{i}]");
                        if (i < army.Units.Count - 1)
                            Console.Write(" -> ");
                    }
                    Console.WriteLine();
                    break;

                case WideBridgeFormation:
                    for (int column = 0; column < 3; column++)
                    {
                        var cells = new List<string>();
                        for (int i = column; i < army.Units.Count; i += 3)
                            cells.Add($"[{i}]");

                        Console.WriteLine($"  Ряд {column + 1}: {string.Join(" -> ", cells)}");
                    }
                    break;

                case WallFormation:
                    Console.Write("  Фронт: ");
                    for (int i = 0; i < army.Units.Count; i++)
                    {
                        Console.Write($"[{i}]");
                        if (i < army.Units.Count - 1)
                            Console.Write(" ");
                    }
                    Console.WriteLine();
                    break;
            }
        }

        private void PrintRoundEvents()
        {
            var events = _logger.GetRoundEvents();
            if (events.Length == 0)
            {
                Console.WriteLine("Раунд пока не содержит событий.");
                return;
            }

            Console.WriteLine($"Раунд {_roundNumber}:");
            foreach (var line in events)
            {
                if (line.Contains("ЛЕЧЕНИЕ", StringComparison.OrdinalIgnoreCase))
                    ConsoleHelpers.WriteLineColored("  " + line, ConsoleColor.Cyan);
                else if (line.Contains("КЛОНИРОВАНИЕ", StringComparison.OrdinalIgnoreCase))
                    ConsoleHelpers.WriteLineColored("  " + line, ConsoleColor.Magenta);
                else if (line.Contains("ВЫСТРЕЛ", StringComparison.OrdinalIgnoreCase))
                    ConsoleHelpers.WriteLineColored("  " + line, ConsoleColor.Green);
                else if (line.Contains("АТАКА", StringComparison.OrdinalIgnoreCase))
                    ConsoleHelpers.WriteLineColored("  " + line, ConsoleColor.Yellow);
                else if (line.Contains("СПОСОБНОСТЬ", StringComparison.OrdinalIgnoreCase))
                    ConsoleHelpers.WriteLineColored("  " + line, ConsoleColor.DarkCyan);
                else if (line.Contains("БАФФ", StringComparison.OrdinalIgnoreCase))
                    ConsoleHelpers.WriteLineColored("  " + line, ConsoleColor.Blue);
                else if (line.Contains("ПОГИБ", StringComparison.OrdinalIgnoreCase) || line.Contains("ПОГИБЛ", StringComparison.OrdinalIgnoreCase))
                    ConsoleHelpers.WriteLineColored("  " + line, ConsoleColor.Red);
                else
                    Console.WriteLine("  " + line);
            }

            Console.WriteLine();
        }

        private void PrintFullLog()
        {
            Console.Clear();
            Console.WriteLine("Полный журнал событий по раундам:");

            var allLines = _logger.GetAllEvents();
            if (allLines.Length == 0)
            {
                Console.WriteLine("Журнал пуст.");
                Console.WriteLine();
                Pause();
                return;
            }

            int? currentRound = null;
            foreach (var line in allLines)
            {
                int? roundFromLine = TryParseRound(line);
                if (roundFromLine.HasValue && roundFromLine != currentRound)
                {
                    currentRound = roundFromLine;
                    Console.WriteLine();
                    ConsoleHelpers.WriteCenteredHeader($"Раунд {currentRound}");
                }

                if (line.Contains("ЛЕЧЕНИЕ", StringComparison.OrdinalIgnoreCase))
                    ConsoleHelpers.WriteLineColored(line, ConsoleColor.Cyan);
                else if (line.Contains("КЛОНИРОВАНИЕ", StringComparison.OrdinalIgnoreCase))
                    ConsoleHelpers.WriteLineColored(line, ConsoleColor.Magenta);
                else if (line.Contains("ВЫСТРЕЛ", StringComparison.OrdinalIgnoreCase))
                    ConsoleHelpers.WriteLineColored(line, ConsoleColor.Green);
                else if (line.Contains("АТАКА", StringComparison.OrdinalIgnoreCase))
                    ConsoleHelpers.WriteLineColored(line, ConsoleColor.Yellow);
                else if (line.Contains("СПОСОБНОСТЬ", StringComparison.OrdinalIgnoreCase))
                    ConsoleHelpers.WriteLineColored(line, ConsoleColor.DarkCyan);
                else if (line.Contains("БАФФ", StringComparison.OrdinalIgnoreCase))
                    ConsoleHelpers.WriteLineColored(line, ConsoleColor.Blue);
                else if (line.Contains("ПОГИБ", StringComparison.OrdinalIgnoreCase) || line.Contains("ПОГИБЛ", StringComparison.OrdinalIgnoreCase))
                    ConsoleHelpers.WriteLineColored(line, ConsoleColor.Red);
                else
                    Console.WriteLine(line);
            }

            Console.WriteLine();
            Pause();
        }

        private bool ShowGameOverScreen(IReadOnlyList<IArmy> armies)
        {
            ConsoleHelpers.WriteCenteredHeader("===== ИГРА ОКОНЧЕНА =====");
            Console.WriteLine();

            IArmy? winner = null;
            if (armies.Count > 0)
            {
                foreach (var army in armies)
                {
                    if (!army.IsDefeated)
                    {
                        winner = army;
                        break;
                    }
                }
            }

            if (winner != null)
                Console.WriteLine($"Победила армия: {winner.Name}");
            else
                Console.WriteLine("Ничья: обе армии уничтожены.");

            Console.WriteLine();
            Console.WriteLine("  1 - выйти из битвы (вернуться в главное меню)");
            Console.WriteLine("  2 - показать полный журнал событий боя");
            Console.WriteLine("  3 - полностью выйти из игры");
            if (_commandInvoker.CanUndo)
                Console.WriteLine("  4 - отменить последний ход (Undo)");
            Console.WriteLine();
            Console.Write("Ваш выбор: ");

            var key = Console.ReadKey(intercept: true);
            Console.WriteLine();

            switch (key.Key)
            {
                case ConsoleKey.D2:
                case ConsoleKey.NumPad2:
                    PrintFullLog();
                    return ShowGameOverScreen(armies);
                case ConsoleKey.D3:
                case ConsoleKey.NumPad3:
                    Environment.Exit(0);
                    return true;
                case ConsoleKey.D4:
                case ConsoleKey.NumPad4:
                    if (_commandInvoker.CanUndo)
                    {
                        _commandInvoker.Undo();
                        return false; // Отменили ход, возвращаемся в игру
                    }
                    else
                    {
                        Console.WriteLine("Нет ходов для отмены.");
                        Pause();
                        return ShowGameOverScreen(armies);
                    }
                case ConsoleKey.D1:
                case ConsoleKey.NumPad1:
                default:
                    return true;
            }
        }

        private static void PrintHeaderSmall()
        {
            ConsoleHelpers.WriteCenteredHeader("Project War — консольный интерфейс боя");
            ConsoleHelpers.WriteSeparator();
        }

        private static void PrintCommandsShort() =>
            Console.WriteLine("\nМеню: 1 - ход, 2 - авто-бой, 3 - журнал, 4 - сохранить, 5 - построение, 6 - выход, 7 - отмена (Undo), 8 - повтор (Redo)");

        private static void PrintMenu()
        {
            Console.WriteLine("\nВыберите действие:");
            Console.WriteLine("  1 - следующий ход боя");
            Console.WriteLine("  2 - авто-бой до конца");
            Console.WriteLine("  3 - показать полный журнал");
            Console.WriteLine("  4 - сохранить игру");
            Console.WriteLine("  5 - сменить построение");
            Console.WriteLine("  6 - выход в главное меню");
            Console.WriteLine("  7 - отменить ход (Undo)");
            Console.WriteLine("  8 - повторить ход (Redo)\n");
        }

        private static void Pause()
        {
            Console.WriteLine("Нажмите любую клавишу, чтобы продолжить...");
            Console.ReadKey(intercept: true);
        }

        private static int? TryParseRound(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return null;
            var start = line.IndexOf("[Раунд ", StringComparison.OrdinalIgnoreCase);
            if (start < 0) return null;
            var end = line.IndexOf(']', start);
            if (end < 0) return null;

            var inner = line.Substring(start + "[Раунд ".Length, end - (start + "[Раунд ".Length));
            if (int.TryParse(inner, out var round)) return round;
            return null;
        }

        private static string GetRealUnitName(IUnit u)
        {
            if (u == null) return "<null>";
            while (u is IUnitWrapper wrapper) u = wrapper.InnerUnit;
            return u?.GetType().Name ?? "<null>";
        }

        private static string GetFormationSlotLabel(IBattlefield battlefield, int index)
        {
            if (battlefield is not Battlefield bf)
                return $"[слот {index + 1}]";

            return bf.CurrentFormation switch
            {
                BridgeFormation => $"[позиция {index + 1}]",
                WideBridgeFormation => $"[ряд {(index % 3) + 1}, место {(index / 3) + 1}]",
                WallFormation => $"[фронт {index + 1}]",
                _ => $"[слот {index + 1}]"
            };
        }

        private IReadOnlyList<IArmy>? SafeGetArmies()
        {
            try { return _armiesProvider.Invoke(); }
            catch { return null; }
        }

        private bool AreMultipleArmiesAlive()
        {
            var armies = SafeGetArmies();
            if (armies == null || armies.Count == 0) return false;
            return armies.Count(a => !a.IsDefeated) > 1;
        }

        public void Dispose()
        {
            _logger?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}