using project_war.Models.Interfaces;
using project_war.Models.Units;

namespace project_war.Models.Factories
{
    /// <summary>
    /// Creator for Archer units
    /// </summary>
    public sealed class ArcherCreator : UnitCreator
    {
        public ArcherCreator(Engine.Interfaces.IConfigurationManager config) : base(config)
        {
        }

        public override IUnit CreateUnit()
        {
            IUnit unit = new Archer();
            return unit;
        }
    }
}