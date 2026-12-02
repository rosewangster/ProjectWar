using project_war.Models.Interfaces;
using project_war.Models.Units;

namespace project_war.Models.Factories
{
    /// <summary>
    /// Creator for Heavy Infantry units
    /// </summary>
    public sealed class HeavyInfantryCreator : UnitCreator
    {
        public HeavyInfantryCreator(Engine.Interfaces.IConfigurationManager config) : base(config)
        {
        }

        public override IUnit CreateUnit()
        {
            IUnit unit = new HeavyInfantry();
            return unit;
        }
    }
}