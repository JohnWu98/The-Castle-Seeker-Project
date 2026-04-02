using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_SkillInfoTips : MonoBehaviour
{
	[SerializeField] private TextMeshProUGUI skillTip;

	public void ShowInfoTip(string _skillTip)
	{
		skillTip.text = _skillTip;
		gameObject.SetActive(true);

		StartCoroutine(HideSkillTipDelay());
	}

	private IEnumerator HideSkillTipDelay()
	{
		yield return new WaitForSecondsRealtime(2);

		gameObject.SetActive(false);
	}
}
