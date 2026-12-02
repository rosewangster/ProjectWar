using project_war.Models.Interfaces;

namespace project_war.Models.Units
{
    public class HeavyInfantry : Unit
    {
        public HeavyInfantry() : base(health: 120, attackDamage: 25, defense: 15, cost: 50) { }
    }
}