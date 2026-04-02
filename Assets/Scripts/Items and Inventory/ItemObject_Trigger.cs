using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemObject_Trigger : MonoBehaviour
{
	private Player player;
	private ItemObject myItemObject => GetComponentInParent<ItemObject>();
	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.GetComponent<Player>() != null)
		{
			if (collision.GetComponent<CharacterStats>().isDead)
				return;

			string itemName = GetComponentInParent<ItemObject>().GetItemData().itemName;
			PlayerManager.instance.player.fx.CreatePopUpText(itemName, Color.yellow);
			myItemObject.PickupItem();
		}
	}
}
