using UnityEngine;

public class PlayerJumpingState : PlayerState
{
    private float timeStartJump;
    public PlayerJumpingState(BaseUnit unit, StateMachine stateMachine) : base(unit, stateMachine)
    {
        
    }

    public override void Enter()
    {
        base.Enter();

        unit.Jump();
        unit.PlayAnimation(unit.animJump, false, true);
        unit.state = UnitState.Jumping;

        isGrounded = false;
        timeStartJump = Time.time;
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (Time.time - timeStartJump > 0.3f)
        {
            if (isGrounded)
            {
                if (!isUsingHorizontal)
                {
                    stateMachine.ChangeState(unit.stateStanding);
                }
                else
                {
                    unit.StopJumping();
                    stateMachine.ChangeState(unit.stateMoving);
                }
            }
            else if (!isUsingHorizontal)
            {
                unit.StopMoving(true, false);
            }
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
        unit.Move(horizontalInputValue);
    }
}
