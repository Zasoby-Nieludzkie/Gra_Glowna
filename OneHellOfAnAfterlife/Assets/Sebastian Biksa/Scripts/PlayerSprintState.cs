using UnityEngine;

public class PlayerSprintState : PlayerBaseState
{
    public PlayerSprintState(PlayerMovement player) : base(player)
    {
    }

    public override void Enter()
    {
        player.Animator.CrossFadeInFixedTime("Sprint", 0.1f);
        Debug.Log("sprint state");
    }

    public override void Update()
    {
        player.Move(player.SprintSpeed);
        if (player.Input.MoveInput.sqrMagnitude <=  0.01f)
        {
            player.SwitchState(player.IdleState);
            return;
        }

        if (!player.Input.IsSprinting)
        {
            player.SwitchState(player.WalkState);
            return;
        }

    }
}
