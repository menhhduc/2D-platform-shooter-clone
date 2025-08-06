public class StateMachine
{
    public BaseState CurrentState { get; private set; }

    public virtual void Initialize(BaseState startingState)
    {
        CurrentState = startingState;
        startingState.Enter();
    }

    public virtual void ChangeState(BaseState newState)
    {
        CurrentState.Exit();

        CurrentState = newState;
        newState.Enter();
    }
}
