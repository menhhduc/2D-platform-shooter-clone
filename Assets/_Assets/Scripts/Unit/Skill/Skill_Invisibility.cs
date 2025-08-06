using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skill_Invisibility : UnitSkill
{
    private IEnumerator ieInvisible;

    public override void Apply()
    {
        if (ieInvisible != null)
            StopCoroutine(ieInvisible);

        ieInvisible = ScheduleInvisible();
        StartCoroutine(ieInvisible);
    }

    IEnumerator ScheduleInvisible()
    {
        while (!hero.isDead)
        {
            hero.SetInvisible(0.75f);
            yield return Yielder.Get(3f);
        }
    }
}