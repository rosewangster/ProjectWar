using System;
using project_war.Models.Interfaces;

namespace project_war.Models.Factories
{
    /// <summary>
    /// Abstract base class for unit creators (Factory Method pattern)
    /// </summary>
    public abstract class UnitCreator
    {
        protected readonly Engine.Interfaces.IConfigurationManager _config;

        protected UnitCreator(Engine.Interfaces.IConfigurationManager config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        /// <summary>
        /// Factory method - each concrete creator implements this
        /// </summary>
        public abstract IUnit CreateUnit();
    }
}