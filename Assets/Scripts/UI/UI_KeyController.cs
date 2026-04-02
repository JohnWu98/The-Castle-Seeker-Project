using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_KeyController : MonoBehaviour
{
	[SerializeField] private string keyCode;
	[SerializeField] private string keyName;
	[SerializeField] private GameObject keyNameObj;
	[SerializeField] private TextMeshProUGUI keyCodeText;
	[SerializeField] private TextMeshProUGUI keyNameText;

	private void OnValidate()
	{
		gameObject.name = "按键 - " + keyCode;
		keyNameObj.name = "功能 - " + keyName;
		keyCodeText.text = keyCode;
		keyNameText.text = keyName;
	}
}
