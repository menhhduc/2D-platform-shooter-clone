public class Skill_DamageUpLowHP : UnitSkill
{
    public override void Apply()
    {
        if (stack <= 0)
            return;

        base.Apply();

        // +1% of base damage (hero + gun) per each 3% HP loss, max 20%

        float percentBuffOnHpLoss = (hero.stats.maxHp - hero.stats.hp) / hero.stats.maxHp / 3f;
        percentBuffOnHpLoss = percentBuffOnHpLoss > 0.2f ? 0.2f : percentBuffOnHpLoss;

        float buff = (hero.stats.BaseStats.attack + hero.gun.stats.BaseStats.damage) * percentBuffOnHpLoss;
        hero.stats.attack += buff;
    }
}