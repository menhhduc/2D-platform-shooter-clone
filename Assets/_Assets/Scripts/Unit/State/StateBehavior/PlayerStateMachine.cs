using UnityEngine;

public class PlayerStateMachine : StateMachine
{
    public override void Initialize(BaseState startingState)
    {
        base.Initialize(startingState);
        EventDispatcher.Instance.RegisterListener(EventID.ButtonJumpDown, EventButtonJumpDown);
        EventDispatcher.Instance.RegisterListener(EventID.ButtonJumpUp, EventButtonJumpUp);
    }

    private void EventButtonJumpDown(Component sender, object param)
    {
        if (CurrentState.Unit.isCanJump)
        {
            ChangeState(CurrentState.Unit.stateJumping);
        }
    }
    
    private void EventButtonJumpUp(Component sender, object param)
    {
        if (CurrentState.Unit.rb.linearVelocity.y > 0f)
        {
            CurrentState.Unit.StopMoving(false,true);
        }
    }
}
