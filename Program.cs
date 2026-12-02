using project_war.Engine;
using project_war.Engine.Interfaces;
using project_war.Models.Factories;
using project_war.Models.Interfaces;
using project_war.Persistence;
using project_war.Persistence.Interfaces;

// Инициализация абстракций (DIP / Composition Root)
IConfigurationManager config = ConfigurationManager.Instance;
IUnitFactory unitFactory = new UnitFactory(config);
IArmyFactory armyFactory = new ArmyFactory(unitFactory);
IGameSaveManager saveManager = new JsonSaveManager(armyFactory, unitFactory);
IGameEngine engine = new GameEngine();

// Инжектируем зависимости в GameService
IGameService gameService = new GameService(armyFactory, saveManager, engine);

// Запуск игры через UI
using project_war.UI.IUserInterface ui = new project_war.UI.ConsoleUserInterface(gameService);
ui.Run();