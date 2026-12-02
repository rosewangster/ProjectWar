using project_war.Models.Interfaces;
using project_war.Models.Units;

namespace project_war.Models.Factories
{
    /// <summary>
    /// Creator for Light Infantry units
    /// </summary>
    public sealed class LightInfantryCreator : UnitCreator
    {
        public LightInfantryCreator(Engine.Interfaces.IConfigurationManager config) : base(config)
        {
        }

        public override IUnit CreateUnit()
        {
            IUnit unit = new LightInfantry();
            return unit;
        }
    }
}