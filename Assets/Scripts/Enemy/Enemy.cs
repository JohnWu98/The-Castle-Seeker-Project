using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
[RequireComponent(typeof(EnemyStats))]
[RequireComponent(typeof(EntityFX))]
[RequireComponent(typeof(ItemDrop))]
public class Enemy : Entity
{
	[SerializeField] protected LayerMask whatIsPlayer;

	[Header("击晕")]
	[Tooltip("眩晕持续时间")]
	public float stunDuration = 1;
	[Tooltip("眩晕击退距离")]
	public Vector2 stunDirection = new Vector2(10, 12);
	protected bool canBeStunned;
	[SerializeField] protected GameObject counterImage;

	[Header("移动 信息")]
	[Tooltip("移动速度")]
	public float moveSpeed = 2;
	[Tooltip("空闲时间")]
	public float idleTime = 2;
	[Tooltip("战斗时间")]
	public float battleTime = 4;
	private float defaultMoveSpeed;

	[Header("攻击 信息")]
	[Tooltip("仇恨距离")]
	public float agroDistance = 2;
	[Tooltip("攻击距离")]
	public float attackDistance = 2;
	[Tooltip("攻击冷却")]
	public float attackCooldown = .4f;
	[Tooltip("最小攻击冷却")]
	public float minAttackCooldown = .35f;
	[Tooltip("最大攻击冷却")]
	public float maxAttackCooldown = .55f;
	[HideInInspector] public float lastTimeAttacked;

	public EnemyStateMachine stateMachine { get; private set; }
	public EntityFX fx { get; private set; }
	private Player player;
	public string lastAnimBoolName { get; private set; }

	protected override void Awake()
	{
		base.Awake();
		stateMachine = new EnemyStateMachine();

		defaultMoveSpeed = moveSpeed;
	}
	protected override void Start()
	{
		base.Start();
		fx = GetComponent<EntityFX>();
	}
	protected override void Update()
	{
		base.Update();
		stateMachine.currentState.Update();
	}
	public virtual void AssignLastAnimName(string _animBoolName)
	{
		lastAnimBoolName = _animBoolName;
	}
	public override void SlowEntityBy(float _slowPercentage, float _slowDuration)
	{
		moveSpeed = moveSpeed * (1 - _slowPercentage);
		anim.speed = anim.speed * (1 - _slowPercentage);

		Invoke("ReturnDefaultSpeed", _slowDuration);
	}

	protected override void ReturnDefaultSpeed()
	{
		base.ReturnDefaultSpeed();

		moveSpeed = defaultMoveSpeed;
	}
	public virtual void FreezeTime(bool _timeFrozen)
	{
		if (_timeFrozen)
		{
			moveSpeed = 0;
			anim.speed = 0;
		}
		else
		{
			moveSpeed = defaultMoveSpeed;
			anim.speed = 1;
		}
	}
	public virtual void FreezeTimeFor(float _duration) => StartCoroutine(FreezeTimerCoroutine(_duration));
	protected virtual IEnumerator FreezeTimerCoroutine(float _seconds)
	{
		FreezeTime(true);

		yield return new WaitForSeconds(_seconds);

		FreezeTime(false);
	}
	public virtual void OpenCounterAttackWindow()
	{
		canBeStunned = true;
		counterImage.SetActive(true);
	}
	public virtual void CloseCounterAttackWindow()
	{
		canBeStunned = false;
		counterImage.SetActive(false);
	}

	public virtual bool CanBeStunned()
	{
		if(canBeStunned)
		{
			CloseCounterAttackWindow();
			return true;
		}
		return false;
	}

	public virtual void AnimationFinishTrigger() => stateMachine.currentState.AnimationFinishTrigger();
	public virtual void AnimationSpecialAttackTrigger()
	{

	}

	public virtual RaycastHit2D isPlayerDetected()
	{
		RaycastHit2D playerDetected = Physics2D.Raycast(wallCheck.position, Vector2.right * facingDir, 50, whatIsPlayer);
		RaycastHit2D wallDetected = Physics2D.Raycast(wallCheck.position, Vector2.right * facingDir, 50, whatIsGround);

		if (wallDetected)
		{
			if(wallDetected.distance < playerDetected.distance)
				return default(RaycastHit2D);
		}

		return playerDetected;
	}
	protected override void OnDrawGizmos()
	{
		base.OnDrawGizmos();
		Gizmos.color = Color.yellow;
		Gizmos.DrawLine(transform.position, new Vector3(transform.position.x + attackDistance * facingDir, transform.position.y));
	}
}
