using project_war.Models.Interfaces;
using project_war.Models.Units;

namespace project_war.Models.Factories
{
    /// <summary>
    /// Creator for Wizard units
    /// </summary>
    public sealed class WizardCreator : UnitCreator
    {
        public WizardCreator(Engine.Interfaces.IConfigurationManager config) : base(config)
        {
        }

        public override IUnit CreateUnit()
        {
            IUnit unit = new Wizard();
            return unit;
        }
    }
}