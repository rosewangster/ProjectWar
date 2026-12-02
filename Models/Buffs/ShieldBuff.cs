using project_war.Models.Interfaces;

namespace project_war.Models.Buffs
{
    public class ShieldBuff : BuffDecoratorBase
    {
        public ShieldBuff(IUnit unit) : base(unit) { }
        public override int DefenseBonus => 3;
        public override int AttackBonus => 0;

        public override int Defense => _innerUnit.Defense + DefenseBonus;
        public override double RemoveChance => 0.20;
        public override string BuffName => "Щит";
    }
}
