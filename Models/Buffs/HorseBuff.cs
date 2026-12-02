using project_war.Models.Interfaces;

namespace project_war.Models.Buffs
{
    public class HorseBuff : BuffDecoratorBase
    {
        public HorseBuff(IUnit unit) : base(unit) { }
        
        public override int DefenseBonus => 1;
        public override int AttackBonus => 2;
        public override int AttackDamage => _innerUnit.AttackDamage + AttackBonus;
        public override int Defense => _innerUnit.Defense + DefenseBonus;

        public override double RemoveChance => 0.25;
        public override string BuffName => "Конь";
    }
}
