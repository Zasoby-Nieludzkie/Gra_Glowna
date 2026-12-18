using UnityEngine;

public class PlayerIdleState : PlayerBaseState
{
    public PlayerIdleState(PlayerMovement player) : base(player){}

    public override void Enter()
    {
        player.Input.OnJumpPressed += HandleJump; 
        Debug.Log("idle state");
        player.Animator.CrossFadeInFixedTime("Idle", 0.1f);
    }
    public override void Exit()
    {
        player.Input.OnJumpPressed -= HandleJump;
    }

    public override void Update()
    {
        player.Move(0f);
        if (player.Input.IsSprinting && player.Input.MoveInput.sqrMagnitude > 0.01f)
        {
            player.SwitchState(player.SprintState);
            return;
        }
        if (player.Input.MoveInput.sqrMagnitude > 0.01f)
        {
            player.SwitchState(player.WalkState);
            return;
        }
    }



    private void HandleJump()
    {
        if (player.IsGrounded) player.SwitchState(player.JumpState);
    }
}

