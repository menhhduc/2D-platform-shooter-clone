using Spine.Unity.Examples;
using UnityEngine;

public class PlayerMovingState : PlayerState
{
    public PlayerMovingState(BaseUnit unit, StateMachine stateMachine) : base(unit, stateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();
        unit.state = UnitState.Moving;
        PlayAnimMoving();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (!isUsingHorizontal)
        {
            if (Mathf.Abs(unit.rb.linearVelocity.x) > 0f)
            {
                Vector2 v = unit.rb.linearVelocity;
                v.x = Mathf.MoveTowards(v.x, 0f, 80f * Time.deltaTime);
                unit.rb.linearVelocity = v;
            }
            else
            {
                stateMachine.ChangeState(unit.stateStanding);
            }
        }
        else if (!isGrounded)
        {
            unit.PlayAnimation(unit.animJump, false);
        }
        else
        {
            PlayAnimMoving();
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
        unit.Move(horizontalInputValue);
    }

    private void PlayAnimMoving()
    {
        if (Mathf.Sign(horizontalInputValue) != Mathf.Sign(unit.skeletonAnimation.Skeleton.ScaleX))
        {
            unit.PlayAnimation(unit.animMoveBack, true);
        }
        else
        {
            unit.PlayAnimation(unit.animMove, true);
        }
    }
}
