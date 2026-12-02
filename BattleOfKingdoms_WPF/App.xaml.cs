using System;
using System.IO;
using System.Windows;
using project_war.Engine;
using project_war.Engine.Interfaces;
using project_war.Models.Factories;
using project_war.Models.Interfaces;
using project_war.Persistence;
using project_war.Persistence.Interfaces;
using BattleOfKingdoms.ViewModels;

namespace BattleOfKingdoms
{
    public partial class App : System.Windows.Application
    {
        public static IGameService    GameService  { get; private set; } = null!;
        public static IGameEngine     GameEngine   { get; private set; } = null!;
        public static NavigationService Navigation { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Composition root
            IConfigurationManager config = ConfigurationManager.Instance;
            IUnitFactory    unitFactory  = new UnitFactory(config);
            IArmyFactory    armyFactory  = new ArmyFactory(unitFactory);
            IGameSaveManager saveManager = new JsonSaveManager(armyFactory, unitFactory);
            GameEngine   = new GameEngine();
            GameService  = new GameService(armyFactory, saveManager, GameEngine);
            Navigation   = new NavigationService();

            // Директория сохранений
            ConfigurationManager.Instance.SavedGamesDirectory = FindSaveDirectory();
        }

        /// <summary>
        /// Ищет saved_games в корне project_war.
        /// </summary>
        private static string FindSaveDirectory()
        {
            string cwd    = Directory.GetCurrentDirectory();
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;

            var candidates = new[]
            {
                // dotnet run из project_war/  (основной сценарий)
                Path.Combine(cwd, "saved_games"),

                // exe в bin/Debug/net9.0-windows/ → 4 уровня вверх
                Path.GetFullPath(Path.Combine(exeDir, "..", "..", "..", "..", "saved_games")),

                // dotnet run из project_war/BattleOfKingdoms_WPF/
                Path.GetFullPath(Path.Combine(cwd, "..", "saved_games")),

                // Рядом с exe (fallback)
                Path.Combine(exeDir, "saved_games"),
            };

            foreach (var path in candidates)
            {
                try
                {
                    if (Directory.Exists(path)) return path;
                    // Если папка не существует, но родительская — это и есть project_war, создаём
                    var parent = Path.GetDirectoryName(path) ?? "";
                    if (Directory.Exists(parent))
                    {
                        // Убеждаемся, что это корень проекта (есть Engine/ или Models/)
                        bool looksLikeRoot = Directory.Exists(Path.Combine(parent, "Engine"))
                                          || Directory.Exists(Path.Combine(parent, "Models"))
                                          || File.Exists(Path.Combine(parent, "project_war.csproj"));
                        if (looksLikeRoot)
                        {
                            Directory.CreateDirectory(path);
                            return path;
                        }
                    }
                }
                catch { }
            }

            // Финальный fallback — создаём рядом с exe
            var fallback = candidates[^1];
            try { Directory.CreateDirectory(fallback); } catch { }
            return fallback;
        }
    }
}
