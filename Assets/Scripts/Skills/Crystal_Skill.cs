using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Crystal_Skill : Skill
{
	[SerializeField] private float crystalDuration;
	[SerializeField] private GameObject crystalPrefab;
	private GameObject currentCrystal;

	[Header("折镜回廊 - 生成魔法水晶，并且可以传送回水晶位置")]
	[SerializeField] private UI_SkillTreeSlot unlockCrystalButton;
	public bool crystalUnlocked { get; private set; }

	[Header("移形换影 - 传送回水晶时留下你的镜像")]
	[SerializeField] private UI_SkillTreeSlot unlockCloneInstaedButton;
	[SerializeField] private bool cloneInsteadOfCrystal;

	[Header("璨晶裂爆 - 水晶会爆炸")]
	[SerializeField] private UI_SkillTreeSlot unlockExplosiveButton;
	[SerializeField] private float explisoveCooldown;
	[SerializeField] private bool canExplode;

	[Header("水晶飞弹 - 水晶会向敌人移动")]
	[SerializeField] private UI_SkillTreeSlot unlockMovingCrystalButton;
	[SerializeField] private bool canMoveToEnemy;
	[SerializeField] private float moveSpeed;

	[Header("多重水晶 - 最多可以生成3个水晶")]
	[SerializeField] private UI_SkillTreeSlot unlockMultiStackButton;
	[SerializeField] private bool canUseMultiStacks;
	[SerializeField] private int amountOfStacks;
	[SerializeField] private float multiStackCooldown;
	[SerializeField] private float useTimeWondow;
	[SerializeField] private List<GameObject> crystalLeft = new List<GameObject>();

	protected override void Start()
	{
		base.Start();

		unlockCrystalButton.GetComponent<Button>().onClick.AddListener(UnlockCrystal);
		unlockCloneInstaedButton.GetComponent<Button>().onClick.AddListener(UnlockCrystalMirage);
		unlockExplosiveButton.GetComponent<Button>().onClick.AddListener(UnlockExplosiveCrystal);
		unlockMovingCrystalButton.GetComponent<Button>().onClick.AddListener(UnlockMovingCrystal);
		unlockMultiStackButton.GetComponent<Button>().onClick.AddListener(UnlockMultiStack);

	}

	#region 解锁水晶技能

	protected override void CheckUnlock()
	{
		UnlockCrystal();
		UnlockCrystalMirage();
		UnlockExplosiveCrystal();
		UnlockMovingCrystal();
		UnlockMultiStack();
	}
	private void UnlockCrystal()
	{
		if (unlockCrystalButton.unlocked)
			crystalUnlocked = true;
	}

	private void UnlockCrystalMirage()
	{
		if (unlockCloneInstaedButton.unlocked)
			cloneInsteadOfCrystal = true;
	}

	private void UnlockExplosiveCrystal()
	{
		if (unlockExplosiveButton.unlocked)
		{
			canExplode = true;
			cooldown = explisoveCooldown;
		}
	}

	private void UnlockMovingCrystal()
	{
		if (unlockMovingCrystalButton.unlocked)
			canMoveToEnemy = true;
	}

	private void UnlockMultiStack()
	{
		if (unlockMovingCrystalButton.unlocked)
			canUseMultiStacks = true;
	}

	#endregion

	public override void UseSkill()
	{
		base.UseSkill();

		if (CanUseMultiCrystal())
			return;

		if (currentCrystal == null)
		{
			CreateCrystal();

		}
		else
		{
			if (canMoveToEnemy)
				return;

			Vector2 playerPos = player.transform.position;
			player.transform.position = currentCrystal.transform.position;
			currentCrystal.transform.position = playerPos;

			if (cloneInsteadOfCrystal)
			{
				SkillManager.instance.clone.CreateClone(currentCrystal.transform, Vector3.zero);
				Destroy(currentCrystal);
			}
			else
			{
				currentCrystal.GetComponent<Crystal_Skill_Controller>()?.FinishCrystal();
			}
		}
	}

	public void CreateCrystal()
	{
		currentCrystal = Instantiate(crystalPrefab, player.transform.position, Quaternion.identity);
		Crystal_Skill_Controller currentCystalScript = currentCrystal.GetComponent<Crystal_Skill_Controller>();

		currentCystalScript.SetupCrystal(crystalDuration, canExplode, canMoveToEnemy, moveSpeed, FindClosestEnemy(currentCrystal.transform), player);
	}

	public void CurrentCrystalChooseRandomTarget() => currentCrystal.GetComponent<Crystal_Skill_Controller>().ChooseRandomEnemy();
	private bool CanUseMultiCrystal()
	{
		if (canUseMultiStacks)
		{
			if (crystalLeft.Count > 0)
			{
				if (crystalLeft.Count == amountOfStacks)
					Invoke("ResetAbility", useTimeWondow);

				cooldown = 0;
				GameObject crystalToSpawn = crystalLeft[crystalLeft.Count - 1];
				GameObject newCrystal = Instantiate(crystalToSpawn, player.transform.position, Quaternion.identity);

				crystalLeft.Remove(crystalToSpawn);

				newCrystal.GetComponent<Crystal_Skill_Controller>().
					SetupCrystal(crystalDuration, canExplode, canMoveToEnemy, moveSpeed, FindClosestEnemy(newCrystal.transform), player);

				if (crystalLeft.Count <= 0)
				{
					cooldown = multiStackCooldown;
					RefilCrystal();
				}


				return true;

			}
		}


		return false;
	}

	private void RefilCrystal()
	{
		int amountToAdd = amountOfStacks - crystalLeft.Count;

		for (int i = 0; i < amountToAdd; i++)
		{
			crystalLeft.Add(crystalPrefab);
		}
	}

	private void ResetAbility()
	{
		if (cooldownTimer > 0)
			return;

		cooldownTimer = multiStackCooldown;
		RefilCrystal();
	}
}
