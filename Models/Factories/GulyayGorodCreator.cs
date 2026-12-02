using project_war.Models.Interfaces;
using project_war.Models.Units;

namespace project_war.Models.Factories
{
    /// <summary>
    /// Creator for City Wall units
    /// </summary>
    public sealed class GulyayGorodCreator : UnitCreator
    {
        public GulyayGorodCreator(Engine.Interfaces.IConfigurationManager config) : base(config)
        {
        }

        public override IUnit CreateUnit()
        {
            // Create the actual city wall
            GulyayGorod wall = new GulyayGorod();

            // Apply proxies to the adapter
            return wall;
        }
    }
}