using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Blackhole_Skill : Skill
{
	[Header("黑洞 - 将敌人困在黑洞里，并造成大量伤害。")]
	[SerializeField] private UI_SkillTreeSlot blackHoleUnlockButton;
	public bool blackholeUnlocked;// { get; private set; }

	[Header("黑洞设置")]
	[SerializeField] private int amountOfAttacks;
	[SerializeField] private float cloneCooldown;
	[SerializeField] private float blackholeDuration;
	[Space]
	[SerializeField] private GameObject blackHolePrefab;
	[SerializeField] private float maxSize;
	[SerializeField] private float growSpeed;
	[SerializeField] private float shrinkSpeed;


	Blackhole_Skill_Controller currentBlackhole;

	private void UnlockBlackhole()
	{
		if (blackHoleUnlockButton.unlocked)
			blackholeUnlocked = true;
	}
	public override bool CanUseSkill()
	{
		return base.CanUseSkill();
	}

	public override void UseSkill()
	{
		base.UseSkill();

		GameObject newBlackHole = Instantiate(blackHolePrefab, player.transform.position, Quaternion.identity);
		currentBlackhole = newBlackHole.GetComponent<Blackhole_Skill_Controller>();
		currentBlackhole.SetupBlackhole(maxSize, growSpeed, shrinkSpeed, amountOfAttacks, cloneCooldown, blackholeDuration);

		AudioManager.instance.PlaySFX(3, player.transform);
		AudioManager.instance.PlaySFX(6, player.transform);
	}

	protected override void Start()
	{
		base.Start();
		blackHoleUnlockButton.GetComponent<Button>().onClick.AddListener(UnlockBlackhole);
	}

	protected override void CheckUnlock()
	{
		UnlockBlackhole();
	}
	protected override void Update()
	{
		base.Update();
	}


	public bool SkillCompleted()
	{
		if (!currentBlackhole)
			return false;


		if (currentBlackhole.playerCanExitState)
		{
			currentBlackhole = null;
			return true;
		}


		return false;
	}

	public float GetBlackholeRadius()
	{
		return maxSize / 2;
	}
	
}
