using project_war.Models.Interfaces;
using project_war.Models.Units;

namespace project_war.Models.Factories
{
    /// <summary>
    /// Creator for Healer units
    /// </summary>
    public sealed class HealerCreator : UnitCreator
    {
        public HealerCreator(Engine.Interfaces.IConfigurationManager config) : base(config)
        {
        }

        public override IUnit CreateUnit()
        {
            IUnit unit = new Healer();
            return unit;
        }
    }
}