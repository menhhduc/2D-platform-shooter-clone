using System;
using UnityEngine;

public class UnitSkill : MonoBehaviour
{
    public SkillName skillName;
    public int stack;

    public virtual int maxStack { get; protected set; } = 1;

    protected static BaseUnit hero => GameController.Instance.player;

    public virtual void Apply()
    {
    }

    public virtual void Trigger()
    {
    }
}