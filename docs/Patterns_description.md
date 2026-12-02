# Общий список паттернов:

Синглтон, фабричный метод, абстрактная фабрика, адаптер, стратегия, наблюдатель, прототип, декоратор, команда

СИНГЛТОН 
Engine\ConfigurationManager.cs - глобальный доступ к настройкам состояния игры

ФАБРИЧНЫЙ МЕТОД
Models\Factories\UnitCreator.cs абстрактный и от него идет создание всех типов юнитов через WizardCreator.cs, HeavyInfantryCreator.cs и тд

АБСТРАКТНАЯ ФАБРИКА
Models\Factories\ArmyFactory.cs - создание коллекций юнитов(армий)

АДАПТЕР
Models\Units\GulyayGorod.cs - адаптер для dll гуляй-города

СТРАТЕГИЯ
Engine\Interfaces\IBattleFormation.cs - интерфейс стратегии, используется в Battlefield.cs для перестроения армий. Реализуется в Engine\Formations\WallFormation.cs,
BridgeFormation.cs, WideBridgeFormation.cs

НАБЛЮДАТЕЛЬ
папка Models\Observers, 2 наблюдателя - DamageLoggerObserver.cs и DeathSoundObserver.cs

ПРОТОТИП
Models\Interfaces\ICanBeCloned.cs - интерфейс возможности клонирования. Реализуется в файлах Models\Units\LightInfantry.cs и Models\Units\Archer.cs

ДЕКОРАТОР
Models\Buffs\BuffDecoratorBase.cs - отвечает за надевание баффов на юнитов, конкретные баффы в папке Models\Buffs. Оборачивание с помощью Models\Interfaces\IUnitWrapper.cs

КОМАНДА
UI\Commands - реализация всех команд интерфейса в этой папке. Интерфейсы - UI\Interfaces\ICommand.cs, UI\Interfaces\IUndoableCommand.cs