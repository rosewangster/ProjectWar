using project_war.Models.Interfaces;

namespace project_war.Models.Buffs
{
    public class SpearBuff : BuffDecoratorBase
    {
        public SpearBuff(IUnit unit) : base(unit) { }
        public override int DefenseBonus => 0;
        public override int AttackBonus => 3;

        public override int AttackDamage => _innerUnit.AttackDamage + AttackBonus;
        public override double RemoveChance => 0.10;
        public override string BuffName => "Копьё";
    }
}
