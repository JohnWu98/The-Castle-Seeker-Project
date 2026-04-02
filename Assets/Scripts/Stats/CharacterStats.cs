using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum StatType
{
	strength,
	agility,
	intelegence,
	vitality,
	damage,
	critChance,
	critPower,
	health,
	armor,
	evasion,
	magicRes,
	fireDamage,
	iceDamage,
	lightingDamage
}
public class CharacterStats : MonoBehaviour
{
	private EntityFX fx;

	[Header("当前生命值")]
	public int currentHealth;

	#region 角色属性
	[Header("主要 数据")]
	[Tooltip("力量")]
	public Stat strength;       // 增加 1点 提高伤害 1点，暴击伤害提高 1%
	[Tooltip("敏捷")]
	public Stat agility;        // 增加 1点 闪避增加 1%，暴击率提高 1%
	[Tooltip("智力")]
	public Stat intelligence;   // 增加 1点 魔法伤害提高 1点，魔法抗性提高 3点
	[Tooltip("活力")]
	public Stat vitality;		// 增加 1点 使生命值增加 5 点

	[Header("进攻 数据")]
	[Tooltip("伤害")]
	public Stat damage;
	[Tooltip("暴击率")]
	public Stat critChance;
	[Tooltip("暴击伤害")]
	public Stat critPower;      // 默认值 150%

	[Header("防御 数据")]
	[Tooltip("最大生命值")]
	public Stat maxHealth;
	[Tooltip("护甲")]
	public Stat armor;
	[Tooltip("闪避")]
	public Stat evasion;
	[Tooltip("魔法抗性")]
	public Stat magicResistance;

	[Header("魔法 数据")]
	[Tooltip("火属性伤害")]
	public Stat fireDamage;
	[Tooltip("冰属性伤害")]
	public Stat iceDamage;
	[Tooltip("电属性伤害")]
	public Stat lightingDamage;

	[Tooltip("是否被点燃")]
	public bool isIgnited;      // 随着时间的推移造成伤害
	[Tooltip("是否被冰冻")]
	public bool isChilled;      // 降低20%护甲
	[Tooltip("是否被惊吓")]
	public bool isShocked;      // 降低20%精度
	#endregion

	[Tooltip("异常状态持续时间")]
	[SerializeField] private float ailmentsDuration = 4;
	private float ignitedTimer;
	private float chilledTimer;
	private float shockedTimer;

	private float igniteDamageCoodlown = .3f;
	private float igniteDamageTimer;
	private int igniteDamage;
	[SerializeField] private GameObject shockStrikePrefab;
	private int shockDamage;

	public System.Action onHealthChanged;
	public bool isDead { get;private set; }
	public bool isInvincible { get; private set; }// 无敌
	private bool isVulnerable; // 易伤
	protected virtual void Start()
	{
		critPower.SetDefaultValue(150);
		currentHealth = GetMaxHealthValue();

		fx = GetComponent<EntityFX>();
	}
	protected virtual void Update()
	{
		ignitedTimer -= Time.deltaTime;
		chilledTimer -= Time.deltaTime;
		shockedTimer -= Time.deltaTime;

		igniteDamageTimer -= Time.deltaTime;


		if (ignitedTimer < 0)
			isIgnited = false;

		if (chilledTimer < 0)
			isChilled = false;

		if (shockedTimer < 0)
			isShocked = false;

		if (isIgnited)
			ApplyIgniteDamage();
	}
	public void MakeVulnerableFor(float _duration) => StartCoroutine(VulnerableCorutine(_duration));

	private IEnumerator VulnerableCorutine(float _duartion)
	{
		isVulnerable = true;

		yield return new WaitForSeconds(_duartion);

		isVulnerable = false;
	}
	public virtual void IncreaseStatBy(int _modifier, float _duration, Stat _statToModify)
	{
		// 增加属性时开启协程
		StartCoroutine(StatModCoroutine(_modifier, _duration, _statToModify));
	}

	private IEnumerator StatModCoroutine(int _modifier, float _duration, Stat _statToModify)
	{
		_statToModify.AddModifier(_modifier);

		yield return new WaitForSeconds(_duration);

		_statToModify.RemoveModifier(_modifier);
	}

	public virtual void DoDamage(CharacterStats _targetStats)
	{
		bool criticalStrike = false;

		if (_targetStats.isInvincible)
			return;

		if (TargetCanAvoidAttack(_targetStats))
			return;

		_targetStats.GetComponent<Entity>().SetupKnockbackDir(transform);

		int totalDamage = damage.GetValue() + strength.GetValue();

		if (CanCrit())
		{
			totalDamage = CalculateCriticalDamage(totalDamage);
			criticalStrike = true;
		}

		fx.CreateHitFx(_targetStats.transform, criticalStrike);

		totalDamage = CheckTargetArmor(_targetStats, totalDamage);
		_targetStats.TakeDamage(totalDamage);

		// 让当前武器有魔法效果
		DoMagicalDamage(_targetStats);

	}

	#region 魔法伤害和瞄准

	public virtual void DoMagicalDamage(CharacterStats _targetStats)
	{
		int _fireDamage = fireDamage.GetValue();
		int _iceDamage = iceDamage.GetValue();
		int _lightingDamage = lightingDamage.GetValue();

		int totalMagicalDamage = _fireDamage + _iceDamage + _lightingDamage + intelligence.GetValue();

		totalMagicalDamage = CheckTargetResistance(_targetStats, totalMagicalDamage);
		_targetStats.TakeDamage(totalMagicalDamage);


		if (Mathf.Max(_fireDamage, _iceDamage, _lightingDamage) <= 0)
			return;


		AttemptyToApplyAilements(_targetStats, _fireDamage, _iceDamage, _lightingDamage);

	}

	private void AttemptyToApplyAilements(CharacterStats _targetStats, int _fireDamage, int _iceDamage, int _lightingDamage)
	{
		bool canApplyIgnite = _fireDamage > _iceDamage && _fireDamage > _lightingDamage;
		bool canApplyChill = _iceDamage > _fireDamage && _iceDamage > _lightingDamage;
		bool canApplyShock = _lightingDamage > _fireDamage && _lightingDamage > _iceDamage;

		while (!canApplyIgnite && !canApplyChill && !canApplyShock)
		{
			if (Random.value < .3f && _fireDamage > 0)
			{
				canApplyIgnite = true;
				_targetStats.ApplyAilments(canApplyIgnite, canApplyChill, canApplyShock);

				return;
			}

			if (Random.value < .5f && _iceDamage > 0)
			{
				canApplyChill = true;
				_targetStats.ApplyAilments(canApplyIgnite, canApplyChill, canApplyShock);

				return;
			}

			if (Random.value < .5f && _lightingDamage > 0)
			{
				canApplyShock = true;

				_targetStats.ApplyAilments(canApplyIgnite, canApplyChill, canApplyShock);
				return;

			}
		}

		if (canApplyIgnite)
			_targetStats.SetupIgniteDamage(Mathf.RoundToInt(_fireDamage * .2f));

		if (canApplyShock)
			_targetStats.SetupShockStrikeDamage(Mathf.RoundToInt(_lightingDamage * .1f));

		_targetStats.ApplyAilments(canApplyIgnite, canApplyChill, canApplyShock);
	}


	public void ApplyAilments(bool _ignite, bool _chill, bool _shock)
	{
		bool canApplyIgnite = !isIgnited && !isChilled && !isShocked;
		bool canApplyChill = !isIgnited && !isChilled && !isShocked;
		bool canApplyShock = !isIgnited && !isChilled;


		if (_ignite && canApplyIgnite)
		{
			isIgnited = _ignite;
			ignitedTimer = ailmentsDuration;

			fx.IgniteFxFor(ailmentsDuration);
		}

		if (_chill && canApplyChill)
		{
			chilledTimer = ailmentsDuration;
			isChilled = _chill;

			float slowPercentage = .2f;

			GetComponent<Entity>().SlowEntityBy(slowPercentage, ailmentsDuration);
			fx.ChillFxFor(ailmentsDuration);
		}

		if (_shock && canApplyShock)
		{
			if (!isShocked)
			{
				ApplyShock(_shock);
			}
			else
			{
				if (GetComponent<Player>() != null)
					return;

				HitNearestTargetWithShockStrike();
			}
		}

	}

	public void ApplyShock(bool _shock)
	{
		if (isShocked)
			return;

		shockedTimer = ailmentsDuration;
		isShocked = _shock;

		fx.ShockFxFor(ailmentsDuration);
	}

	private void HitNearestTargetWithShockStrike()
	{
		Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 25);

		float closestDistance = Mathf.Infinity;
		Transform closestEnemy = null;

		foreach (var hit in colliders)
		{
			if (hit.GetComponent<Enemy>() != null && Vector2.Distance(transform.position, hit.transform.position) > 1)
			{
				float distanceToEnemy = Vector2.Distance(transform.position, hit.transform.position);

				if (distanceToEnemy < closestDistance)
				{
					closestDistance = distanceToEnemy;
					closestEnemy = hit.transform;
				}
			}

			if (closestEnemy == null)            // 如果不想让电击目标被电击击中就删除
				closestEnemy = transform;
		}


		if (closestEnemy != null)
		{
			GameObject newShockStrike = Instantiate(shockStrikePrefab, transform.position, Quaternion.identity);
			newShockStrike.GetComponent<ShockStrike_Controller>().Setup(shockDamage, closestEnemy.GetComponent<CharacterStats>());
		}
	}
	private void ApplyIgniteDamage()
	{
		if (igniteDamageTimer < 0)
		{
			DecreaseHealthBy(igniteDamage);

			if (currentHealth < 0 && !isDead)
				Die();

			igniteDamageTimer = igniteDamageCoodlown;
		}
	}

	public void SetupIgniteDamage(int _damage) => igniteDamage = _damage;
	public void SetupShockStrikeDamage(int _damage) => shockDamage = _damage;

	#endregion

	public virtual void TakeDamage(int _damage)
	{
		if (isInvincible)
			return;

		DecreaseHealthBy(_damage);

		GetComponent<Entity>().DamageImpact();
		fx.StartCoroutine("FlashFX");

		if (currentHealth <= 0 && !isDead)
			Die();
	}
	public virtual void IncreaseHealthBy(int _amount)
	{
		currentHealth += _amount;

		if (currentHealth > GetMaxHealthValue())
			currentHealth = GetMaxHealthValue();

		if (onHealthChanged != null)
			onHealthChanged();
	}
	protected virtual void DecreaseHealthBy(int _damage)
	{
		if (isVulnerable)
			_damage = Mathf.RoundToInt(_damage * 1.1f);

		currentHealth -= _damage;

		if (_damage > 0)
		{
			if(GetComponent<PlayerStats>() != null)
				fx.CreatePopUpText(_damage.ToString(), Color.white);
			else if(GetComponent<EnemyStats>() != null)
				fx.CreatePopUpText(_damage.ToString(), Color.red);

		}

		if (onHealthChanged != null)
			onHealthChanged();
	}

	protected virtual void Die()
	{
		isDead = true;
	}
	public void KillEntity()
	{
		if (!isDead)
			Die();
	}
	public void MakeInvincible(bool _invincible) => isInvincible = _invincible;

	#region 统计数据计算
	// 计算护甲
	protected int CheckTargetArmor(CharacterStats _targetStats, int totalDamage)
	{
		if (_targetStats.isChilled)
			totalDamage -= Mathf.RoundToInt(_targetStats.armor.GetValue() * .8f);
		else
			totalDamage -= _targetStats.armor.GetValue();


		totalDamage = Mathf.Clamp(totalDamage, 0, int.MaxValue);
		return totalDamage;
	}

	// 计算魔法伤害
	private int CheckTargetResistance(CharacterStats _targetStats, int totalMagicalDamage)
	{
		totalMagicalDamage -= _targetStats.magicResistance.GetValue() + (_targetStats.intelligence.GetValue() * 3);
		totalMagicalDamage = Mathf.Clamp(totalMagicalDamage, 0, int.MaxValue);
		return totalMagicalDamage;
	}
	public virtual void OnEvasion()
	{

	}
	// 闪避攻击
	protected bool TargetCanAvoidAttack(CharacterStats _targetStats)
	{
		int totalEvasion = _targetStats.evasion.GetValue() + _targetStats.agility.GetValue();

		if (isShocked)
			totalEvasion += 20;

		if (Random.Range(0, 100) < totalEvasion)
		{
			_targetStats.OnEvasion();
			return true;
		}

		return false;
	}

	// 暴击率
	protected bool CanCrit()
	{
		int totalCriticalChance = critChance.GetValue() + agility.GetValue();

		if (Random.Range(0, 100) <= totalCriticalChance)
		{
			return true;
		}
		return false;
	}
	// 计算暴击伤害
	protected int CalculateCriticalDamage(int _damage)
	{
		float totalCritPower = (critPower.GetValue() + strength.GetValue()) * .01f;
		float critDamage = _damage * totalCritPower;

		return Mathf.RoundToInt(critDamage);
	}

	public int GetMaxHealthValue()
	{
		return maxHealth.GetValue() + vitality.GetValue() * 5;
	}

	#endregion
	public Stat GetStat(StatType _statType)
	{
		if (_statType == StatType.strength) return strength;
		else if (_statType == StatType.agility) return agility;
		else if (_statType == StatType.intelegence) return intelligence;
		else if (_statType == StatType.vitality) return vitality;
		else if (_statType == StatType.damage) return damage;
		else if (_statType == StatType.critChance) return critChance;
		else if (_statType == StatType.critPower) return critPower;
		else if (_statType == StatType.health) return maxHealth;
		else if (_statType == StatType.armor) return armor;
		else if (_statType == StatType.evasion) return evasion;
		else if (_statType == StatType.magicRes) return magicResistance;
		else if (_statType == StatType.fireDamage) return fireDamage;
		else if (_statType == StatType.iceDamage) return iceDamage;
		else if (_statType == StatType.lightingDamage) return lightingDamage;

		return null;
	}
}
