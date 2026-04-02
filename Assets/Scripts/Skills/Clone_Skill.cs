using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Clone_Skill : Skill
{
    [Header("克隆信息")]
	[SerializeField] private float attackMultiplier;
	[SerializeField] private GameObject clonePrefab;
	[SerializeField] private float cloneDuration;
	[Space]

	[Header("形影相协 - 镜像可以攻击目标")]
	[SerializeField] private UI_SkillTreeSlot cloneAttackUnlockButton;
	[SerializeField] private float cloneAttackMultiplier;
	[SerializeField] private bool canAttack;

	[Header("浮光掠影 - 镜像造成更高伤害，且附加特殊效果")]
	[SerializeField] private UI_SkillTreeSlot aggresiveCloneUnlockButton;
	[SerializeField] private float aggresiveCloneAttackMultiplier;
	public bool canApplyOnHitEffect { get; private set; }

	[Header("琉璃幻象 - 将镜像替换为水晶")]
	[SerializeField] private UI_SkillTreeSlot crystalInseadUnlockButton;
	public bool crystalInseadOfClone;

	[Header("生生不息 - 镜像攻击时生成更多镜像")]
	[SerializeField] private UI_SkillTreeSlot multipleUnlockButton;
	[SerializeField] private float multiCloneAttackMultiplier;
	[SerializeField] private bool canDuplicateClone;
	[SerializeField] private float chanceToDuplicate;

	protected override void Start()
	{
		base.Start();
		cloneAttackUnlockButton.GetComponent<Button>().onClick.AddListener(UnlockCloneAttack);
		aggresiveCloneUnlockButton.GetComponent<Button>().onClick.AddListener(UnlockAggresiveClone);
		multipleUnlockButton.GetComponent<Button>().onClick.AddListener(UnlockMultiClone);
		crystalInseadUnlockButton.GetComponent<Button>().onClick.AddListener(UnlockCrystalInstead);
	}

	#region 解锁克隆技能

	protected override void CheckUnlock()
	{
		UnlockCloneAttack();
		UnlockAggresiveClone();
		UnlockMultiClone();
		UnlockCrystalInstead();
	}
	private void UnlockCloneAttack()
	{
		if (cloneAttackUnlockButton.unlocked)
		{
			canAttack = true;
			attackMultiplier = cloneAttackMultiplier;
		}
	}

	private void UnlockAggresiveClone()
	{
		if (aggresiveCloneUnlockButton.unlocked)
		{
			canApplyOnHitEffect = true;
			attackMultiplier = aggresiveCloneAttackMultiplier;
		}
	}

	private void UnlockMultiClone()
	{
		if (multipleUnlockButton.unlocked)
		{
			canDuplicateClone = true;
			attackMultiplier = multiCloneAttackMultiplier;
		}
	}

	private void UnlockCrystalInstead()
	{
		if (crystalInseadUnlockButton.unlocked)
		{
			crystalInseadOfClone = true;
		}
	}


	#endregion
	public void CreateClone(Transform _clonePosition, Vector3 _offset)
	{

		if (crystalInseadOfClone)
		{
			SkillManager.instance.crystal.CreateCrystal();
			return;
		}

		GameObject newClone = Instantiate(clonePrefab);

		newClone.GetComponent<Clone_Skill_Controller>().
			SetupClone(_clonePosition, cloneDuration, canAttack, _offset, canDuplicateClone, chanceToDuplicate, player, attackMultiplier);
	}

	public void CreateCloneWithDelay(Transform _enemyTransform)
	{
		StartCoroutine(CloneDelayCoroutine(_enemyTransform, new Vector3(2 * player.facingDir, 0)));
	}

	private IEnumerator CloneDelayCoroutine(Transform _trasnform, Vector3 _offset)
	{
		yield return new WaitForSeconds(.4f);
		CreateClone(_trasnform, _offset);
	}
	
}
