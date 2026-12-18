using UnityEngine;

public class PlayerWalkState:PlayerBaseState
{
    public PlayerWalkState(PlayerMovement player) : base(player){}

    public override void Enter()
    {
        player.Animator.CrossFadeInFixedTime("Walk", 0.1f);
        Debug.Log("walk state");
    }

    public override void Update()
    {
        player.Move(player.WalkSpeed);
        if (player.Input.MoveInput.sqrMagnitude <= 0.01f)
        {
            player.SwitchState(player.IdleState);
            return;
        }
        if (player.Input.IsSprinting)
        {
            player.SwitchState(player.SprintState);
            return;
        }

    }
}
