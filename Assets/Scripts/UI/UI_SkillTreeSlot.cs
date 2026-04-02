using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UI_SkillTreeSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISaveManager
{
	private UI ui;
	private Image skillImage;

	[SerializeField] private int skillCost;
	[SerializeField] private string skillName;
	[TextArea]
	[SerializeField] private string skillDescription;
	[SerializeField] private Color lockedSkillColor;


	public bool unlocked;

	[SerializeField] private UI_SkillTreeSlot[] shouldBeUnlocked;
	[SerializeField] private UI_SkillTreeSlot[] shouldBeLocked;

	private string infoTip = "该技能与其他技能互斥!";

	private void OnValidate()
	{
		gameObject.name = "技能 - " + skillName;
	}

	private void Awake()
	{
		GetComponent<Button>().onClick.AddListener(() => UnlockSkillSlot());
	}

	private void Start()
	{
		skillImage = GetComponent<Image>();
		ui = GetComponentInParent<UI>();

		skillImage.color = lockedSkillColor;

		if (unlocked)
			skillImage.color = Color.white;
	}

	public void UnlockSkillSlot()
	{
		if (unlocked)
			return;

		for (int i = 0; i < shouldBeUnlocked.Length; i++)
		{
			if (shouldBeUnlocked[i].unlocked == false)
			{
				ui.skillInfoTips.ShowInfoTip(infoTip);
				return;
			}
		}

		for (int i = 0; i < shouldBeLocked.Length; i++)
		{
			if (shouldBeLocked[i].unlocked == true)
			{
				ui.skillInfoTips.ShowInfoTip(infoTip);
				return;
			}
		}

		if (PlayerManager.instance.HaveEnoughMoney(skillCost) == false)
			return;

		unlocked = true;
		skillImage.color = Color.white;
	}
	public void OnPointerEnter(PointerEventData eventData)
	{
		ui.skillToolTip.ShowToolTip(skillDescription, skillName, skillCost);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		ui.skillToolTip.HideToolTip();
	}

	#region 加载与保存数据
	public void LoadData(GameData _data)
	{
		if (_data.skillTree.TryGetValue(skillName, out bool value))
		{
			unlocked = value;
		}
	}

	public void SaveData(ref GameData _data)
	{
		if (_data.skillTree.TryGetValue(skillName, out bool value))
		{
			_data.skillTree.Remove(skillName);
			_data.skillTree.Add(skillName, unlocked);
		}
		else
			_data.skillTree.Add(skillName, unlocked);
	}
	#endregion
}
