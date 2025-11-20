using UnityEngine;

public class Player_IdleState : Player_GroundedState
{
    public Player_IdleState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.SetVelocity(0, rb.linearVelocity.y); // x축 속도 0으로 고정 <- 미끄럼 방지
    }


    public override void Update()
    {
        base.Update();

        if(player.moveInput.x != 0)
        {
            stateMachine.ChangeState(player.moveState);
        }
    }

}
