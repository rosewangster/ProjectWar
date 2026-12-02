using System;
using System.Collections.Generic;
using project_war.Models.Interfaces;
using project_war.Models.Units;

namespace project_war.Models.Factories
{
    /// <summary>
    /// Registry that holds all unit creators
    /// </summary>
    public sealed class UnitCreatorRegistry : IUnitFactory
    {
        private readonly Dictionary<Type, UnitCreator> _creators = new Dictionary<Type, UnitCreator>();
        private readonly Engine.Interfaces.IConfigurationManager _config;

        public UnitCreatorRegistry(Engine.Interfaces.IConfigurationManager config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            RegisterDefaultCreators();
        }

        private void RegisterDefaultCreators()
        {
            // Register all unit creators
            RegisterCreator<LightInfantry>(new LightInfantryCreator(_config));
            RegisterCreator<HeavyInfantry>(new HeavyInfantryCreator(_config));
            RegisterCreator<Archer>(new ArcherCreator(_config));
            RegisterCreator<Healer>(new HealerCreator(_config));
            RegisterCreator<Wizard>(new WizardCreator(_config));
            RegisterCreator<GulyayGorod>(new GulyayGorodCreator(_config));
        }

        /// <summary>
        /// Register a new unit type with its creator
        /// </summary>
        public void RegisterCreator<T>(UnitCreator creator) where T : IUnit
        {
            _creators[typeof(T)] = creator;
        }

        /// <summary>
        /// Create a unit by type
        /// </summary>
        public IUnit Create(Type unitType)
        {
            ArgumentNullException.ThrowIfNull(unitType);

            if (_creators.TryGetValue(unitType, out UnitCreator? creator) && creator != null)
            {
                return creator.CreateUnit();
            }

            throw new ArgumentException($"Unsupported unit type: {unitType.FullName}", nameof(unitType));
        }

        /// <summary>
        /// Generic version for easier use
        /// </summary>
        public IUnit Create<T>() where T : IUnit
        {
            return Create(typeof(T));
        }
    }
}