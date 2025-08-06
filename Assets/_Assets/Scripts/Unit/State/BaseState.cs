public abstract class BaseState
{
    public BaseUnit Unit
    {
        get { return Unit; }
    }

    protected BaseUnit unit;
    protected StateMachine stateMachine;

    protected BaseState(BaseUnit unit, StateMachine stateMachine)
    {
        this.unit = unit;
        this.stateMachine = stateMachine;
    }

    public virtual void Enter() { }
    public virtual void Exit() { }
    public virtual void HandleInput() { }
    public virtual void LogicUpdate() { }
    public virtual void PhysicsUpdate() { }
}
