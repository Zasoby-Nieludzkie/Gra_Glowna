using UnityEngine;

public class PlayerJumpState : PlayerBaseState
{
    public PlayerJumpState(PlayerMovement player) :base(player){}
    private float speed;
    
    public override void Enter()
    {
        Debug.Log("Jump State");
        player.Animator.CrossFadeInFixedTime("Jump", 0.2f);
        player.Jump();
    }

    public override void Update()
    {
        if (player.Input.IsSprinting) speed = player.SprintSpeed;
        else speed = player.WalkSpeed;
        
        player.Move(speed);
        
        if (player.IsGrounded && player.VerticalVelocity < 0f)
        {

            if (player.Input.IsSprinting && player.Input.MoveInput.sqrMagnitude > 0f)
            {
                player.SwitchState(player.SprintState);
            }
            else if (player.Input.MoveInput.sqrMagnitude > 0f)
            {
                player.SwitchState(player.WalkState);
            }
            else player.SwitchState(player.IdleState);
        }


    }
}

