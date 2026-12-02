using project_war.Models.Interfaces;

namespace project_war.Models.Buffs
{
    public class HelmBuff : BuffDecoratorBase
    {
        public HelmBuff(IUnit unit) : base(unit) { }
        
        public override int DefenseBonus => 2;
        public override int AttackBonus => 0;

        public override int Defense => _innerUnit.Defense + DefenseBonus;
        public override double RemoveChance => 0.15;
        public override string BuffName => "Шлем";
    }
}
