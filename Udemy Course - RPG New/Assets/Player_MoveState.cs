using UnityEngine;

public class Player_MoveState : Player_GroundedState //groundedState 상속
{
    public Player_MoveState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName)
    {

    }

    public override void Update()
    {
        base.Update();

        if (player.moveInput.x == 0)
        {
            stateMachine.ChangeState(player.idleState);
        }

        player.SetVelocity(player.moveInput.x * player.moveSpeed, rb.linearVelocity.y); //player에서 ctx로 이동 값 전달 받고 있음
    }

}
