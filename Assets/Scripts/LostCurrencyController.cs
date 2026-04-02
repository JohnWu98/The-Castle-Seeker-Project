using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LostCurrencyController : MonoBehaviour
{
	public int currency;

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.GetComponent<Player>() != null)
		{
			Debug.Log("捡起货币！");
			PlayerManager.instance.currency += currency;
			Destroy(this.gameObject);
		}
	}
}
