using UnityEngine;

public class PlayerState : BaseState
{
    protected bool isGrounded;
    protected RaycastHit2D standingOn => hits[0];
    
    protected float horizontalInputValue;
    protected bool isUsingHorizontal;
    
    protected float verticalInputValue;
    protected bool isUsingVerticalUp, isUsingVerticalDown;
    
    private RaycastHit2D[] hits = new RaycastHit2D[1];
    private float lastLookAtDir = 1;

    public PlayerState(BaseUnit unit, StateMachine stateMachine) : base(unit, stateMachine)
    {
        
    }

    public override void Enter()
    {
        base.Enter();
        HandleInput();
    }

    public override void HandleInput()
    {
        // Replace joystick input with keyboard input
        horizontalInputValue = Input.GetAxis(StaticValue.keyboardHorizontal);
        isUsingHorizontal = (horizontalInputValue > StaticValue.horizontalValueChange || horizontalInputValue < -StaticValue.horizontalValueChange);

        verticalInputValue = Input.GetAxis(StaticValue.keyboardVertical); // Uses W/S or Up/Down arrow keys
        float f = horizontalInputValue != 0 ? Mathf.Abs(verticalInputValue / horizontalInputValue) : 1f;
        isUsingVerticalUp = verticalInputValue > StaticValue.verticalValueChange && f > 0.5f;
        isUsingVerticalDown = verticalInputValue < -StaticValue.verticalValueChange && f > 0.5f;

        isGrounded = Physics2D.RaycastNonAlloc(unit.transform.position, (unit.groundCheck.position - unit.transform.position).normalized, hits, Vector2.Distance(unit.transform.position, unit.groundCheck.position), unit.layerMaskCheckObstacle) > 0;

        unit.SetFriction(isGrounded);

        if (isUsingHorizontal)
        {
            lastLookAtDir = Mathf.Sign(horizontalInputValue);
        }

        if (unit.target == null)
        {
            unit.aimPivot.localEulerAngles = Vector2.zero;
            unit.UpdateDirection(lastLookAtDir > 0);
        }
    }
}
