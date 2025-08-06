public class Skill_AttackSpeedUpLowHP : UnitSkill
{
    public override void Apply()
    {
        if (stack <= 0)
            return;

        base.Apply();

        // -0.4% base gun fireRate for each 1% HP loss, max 30%

        float percentBuffOnHpLoss = (hero.stats.maxHp - hero.stats.hp) / hero.stats.maxHp * 0.4f;
        percentBuffOnHpLoss = percentBuffOnHpLoss > 0.3f ? 0.3f : percentBuffOnHpLoss;
        float buff = hero.gun.stats.BaseData.fireRate * percentBuffOnHpLoss;
        hero.gun.stats.fireRate -= buff;
    }
}