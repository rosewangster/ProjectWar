using System;
using project_war.Models.Interfaces;

namespace project_war.Models.Factories
{
    /// <summary>
    /// Фабрика для создания юнитов.
    /// Now implemented using Factory Method pattern internally
    /// </summary>
    public sealed class UnitFactory(Engine.Interfaces.IConfigurationManager config) : IUnitFactory
    {
        private readonly UnitCreatorRegistry _registry = new UnitCreatorRegistry(config);

        /// <inheritdoc />
        public IUnit Create(Type unitType)
        {
            // Delegate to the registry which uses Factory Method pattern
            return _registry.Create(unitType);
        }
    }
}