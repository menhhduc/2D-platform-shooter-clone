using UnityEngine;

public class PlayerStandingState : PlayerState
{
    public PlayerStandingState(BaseUnit unit, StateMachine stateMachine) : base(unit, stateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();

        unit.Idle();
        unit.state = UnitState.Standing;

        if (unit.target == null)
        {
            unit.PlayAnimation(unit.animStand, true);
        }
        else
        {
            unit.PlayAnimation(unit.animStopMove, false, true);
        }
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (isUsingHorizontal)
        {
            stateMachine.ChangeState(unit.stateMoving);
        }
        else
        {
            if (unit.target != null && unit.skeletonAnimation.AnimationName.Equals(unit.animStopMove))
            {
                unit.PlayAnimation(unit.animStopMove, false, true, 0);
            }

            if (isUsingVerticalDown)
            {
                if (isGrounded && standingOn.collider.CompareTag(StaticValue.onewayTag))
                {
                    unit.IgnoreOneWayPlatform(0.5f);
                }
            }
            else if (isGrounded)
            {
                unit.ResetIgnoreOneWay();
            }
        }
    }
}
