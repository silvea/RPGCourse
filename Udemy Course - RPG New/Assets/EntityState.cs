using UnityEngine;

public abstract class EntityState
{
    protected Player player;
    protected StateMachine stateMachine;
    protected string animBoolName;

    protected Animator anim;
    protected Rigidbody2D rb;
    protected PlayerInputSet input;

    public EntityState(Player player, StateMachine stateMachine, string animBoolName)
    {
        this.player = player;
        this.stateMachine = stateMachine;
        this.animBoolName = animBoolName;

        anim = player.anim; //플레이어의 애니메이터 컴포넌트를 가져옴
        rb = player.rb;     //플레이어의 리지드바디2D 컴포넌트를 가져옴
        input = player.input;
    }

    //상태가 바뀔대마다 호출되는 함수
    public virtual void Enter()
    {
        anim.SetBool(animBoolName, true);
    }


    public virtual void Update()
    {
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
    }
    
    //상태를 나갈때와 바뀔때 호출되는 함수
    public virtual void Exit()
    {
        anim.SetBool(animBoolName, false);
    }
}
