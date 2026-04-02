using Cinemachine;
using System.Collections;
using UnityEngine;

public class Player : Entity
{
	[Header("攻击 信息")]
	[Tooltip("攻击击退")]
	public Vector2[] attackMovement;
	[Tooltip("连击间隔")]
	public float counterAttackDuration = .2f;

	public bool isBusy { get; private set; }

	[Header("移动 信息")]
	[Tooltip("移动速度")]
	public float moveSpeed = 8f;
	[Tooltip("跳跃力度")]
	public float jumpForce = 12f;
	[Tooltip("剑返回时的冲击力")]
	public float swordReturnImpact;
	private float defaultMoveSpeed;
	private float defaultJumpForce;

	[Header("冲刺 信息")]
	[Tooltip("冲刺速度")]
	public float dashSpeed;
	[Tooltip("冲刺持续时间")]
	public float dashDuration;
	private float defaultDashSpeed;
	public float dashDir { get; private set; }

	public SkillManager skill { get; private set; }
	public GameObject sword { get; private set; }
	public PlayerFX fx { get; private set; }

	public CinemachineVirtualCamera virtualCam;
	private CinemachineFramingTransposer transposer;
	private float DefaultDeadZoneHeight;
	private float deadZoneReturnSpeed = 1.5f;

	#region 状态
	public PlayerStateMachine stateMachine { get; private set; }
	public PlayerIdleState idleState { get; private set; }
	public PlayerMoveState moveState { get; private set; }
	public PlayerJumpState jumpState { get; private set; }
	public PlayerAirState airState { get; private set; }
	public PlayerDashState dashState { get; private set; }
	public PlayerWallSliderState wallSliderState { get; private set; }
	public PlayerWallJumpState wallJumpState { get; private set; }
	public PlayerPrimaryAttackState primaryAttack { get; private set; }
	public PlayerCounterAttackState counterAttack { get; private set; }
	public PlayerAimSwordState aimSword { get; private set; }
	public PlayerCatchSwordState catchSword { get; private set; }
	public PlayerBlackholeState blackHole { get; private set; }
	public PlayerDeadState deadState { get; private set; }
	#endregion

	protected override void Awake()
	{
		base.Awake();
		stateMachine = new PlayerStateMachine();

		idleState = new PlayerIdleState(this, stateMachine, "Idle");
		moveState = new PlayerMoveState(this, stateMachine, "Move");
		jumpState = new PlayerJumpState(this, stateMachine, "Jump");
		airState = new PlayerAirState(this, stateMachine, "Jump");
		dashState = new PlayerDashState(this, stateMachine, "Dash");
		wallSliderState = new PlayerWallSliderState(this, stateMachine, "WallSlider");
		wallJumpState = new PlayerWallJumpState(this, stateMachine, "Jump");
		primaryAttack = new PlayerPrimaryAttackState(this, stateMachine, "Attack");
		counterAttack = new PlayerCounterAttackState(this, stateMachine, "CounterAttack");

		aimSword = new PlayerAimSwordState(this, stateMachine, "AimSword");
		catchSword = new PlayerCatchSwordState(this, stateMachine, "CatchSword");
		blackHole = new PlayerBlackholeState(this, stateMachine, "Jump");
		deadState = new PlayerDeadState(this, stateMachine, "Die");
	}
	protected override void Start()
	{
		base.Start();

		if (virtualCam != null)
		{
			transposer = virtualCam.GetCinemachineComponent<CinemachineFramingTransposer>();
			if (transposer != null)
			{
				DefaultDeadZoneHeight = transposer.m_DeadZoneHeight;
			}
		}

		fx = GetComponent<PlayerFX>();

		skill = SkillManager.instance;
		stateMachine.Initialize(idleState);

		defaultMoveSpeed = moveSpeed;
		defaultJumpForce = jumpForce;
		defaultDashSpeed = dashSpeed;
	}
	protected override void Update()
	{
		if (Time.timeScale == 0)
			return;

		base.Update();
		stateMachine.currentState.Update();
		CheckForDashInput();

		if (Input.GetKeyDown(KeyCode.F) && skill.crystal.crystalUnlocked)
			skill.crystal.CanUseSkill();

		if (Input.GetKeyDown(KeyCode.Alpha1))
			Inventory.instance.UseFlask();

		if (!IsGroundedDetected())
			transposer.m_DeadZoneHeight = Mathf.Lerp(transposer.m_DeadZoneHeight, 2, Time.deltaTime * deadZoneReturnSpeed);
		else
			transposer.m_DeadZoneHeight = Mathf.Lerp(transposer.m_DeadZoneHeight, DefaultDeadZoneHeight, Time.deltaTime * deadZoneReturnSpeed);

	}

	public override void SlowEntityBy(float _slowPercentage, float _slowDuration)
	{
		moveSpeed = moveSpeed * (1 - _slowPercentage);
		jumpForce = jumpForce * (1 - _slowPercentage);
		dashSpeed = dashSpeed * (1 - _slowPercentage);
		anim.speed = anim.speed * (1 - _slowPercentage);

		Invoke("ReturnDefaultSpeed", _slowDuration);

	}

	protected override void ReturnDefaultSpeed()
	{
		base.ReturnDefaultSpeed();

		moveSpeed = defaultMoveSpeed;
		jumpForce = defaultJumpForce;
		dashSpeed = defaultDashSpeed;
	}
	public void AssignNewSword(GameObject _newSword)
	{
		sword = _newSword;
	}

	public void CatchTheSword()
	{
		stateMachine.ChangeState(catchSword);
		Destroy(sword);
	}
	public void ExitBlackHoleAbility()
	{
		stateMachine.ChangeState(airState);
	}
	public IEnumerator BusyFor(float _seconds)
	{
		isBusy = true;
		yield return new WaitForSeconds(_seconds);
		isBusy = false;
	}

	public void AnimationTrigger() => stateMachine.currentState.AnimationFinishTrigger();
	private void CheckForDashInput()
	{

		if (IsWallDetected())
			return;

		if (skill.dash.dashUnlocked == false)
			return;

		if (Input.GetKeyDown(KeyCode.LeftShift) && SkillManager.instance.dash.CanUseSkill())
		{
			dashDir = Input.GetAxisRaw("Horizontal");
			if (dashDir == 0)
			{
				dashDir = facingDir;
			}
			stateMachine.ChangeState(dashState);
		}
	}
	public override void Die()
	{
		base.Die();
		stateMachine.ChangeState(deadState);
	}
	protected override void SetupZeroKnockbackPower()
	{
		knockbackPower = new Vector2(0, 0);
	}
}
