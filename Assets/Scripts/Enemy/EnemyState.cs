using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyState
{
	protected EnemyStateMachine stateMachine;
	protected Enemy enemyBase;
	protected Rigidbody2D rb;

	private string animBoolName;

	/// <summary>
	/// 状态计时器，进入当前状态时开始计时
	/// </summary>
	protected float stateTimer;
	/// <summary>
	/// 状态机当前动画完成时触发
	/// </summary>
	protected bool triggerCalled;

	public EnemyState(Enemy _enemyBase, EnemyStateMachine _stateMachine,string _animBoolName)
	{
		this.enemyBase = _enemyBase;
		this.stateMachine = _stateMachine;
		this.animBoolName = _animBoolName;
	}

    public virtual void Enter()
    {
		triggerCalled = false;
		rb = enemyBase.rb;
		enemyBase.anim.SetBool(animBoolName, true);
	}
	public virtual void Exit()
	{
		enemyBase.anim.SetBool(animBoolName, false);
		enemyBase.AssignLastAnimName(animBoolName);
	}
	public virtual void Update()
	{
		stateTimer -= Time.deltaTime;
	}

	public virtual void AnimationFinishTrigger()
	{
		triggerCalled = true;
	}
}
