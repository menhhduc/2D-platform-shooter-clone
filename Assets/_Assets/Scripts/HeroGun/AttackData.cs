using System;


[Serializable]
public class AttackData
{
    public string source;
    public float damage;
    public bool isCritical;

    public void SetStats(UnitStats stats)
    {
        damage = stats.attackTime;
    }

    public void Reset()
    {
        damage = 0f;
        isCritical = false;
    }
}
