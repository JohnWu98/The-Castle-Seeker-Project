using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EquipmentType
{
	[Tooltip("武器")]
	Weapon,
	[Tooltip("护甲")]
	Armor,
	[Tooltip("护身符")]
	Amulet,
	[Tooltip("药瓶")]
	Flask
}

[CreateAssetMenu(fileName = "New Item Data", menuName = "Data/Equipment")]
public class ItemData_Equipment : ItemData
{
	public EquipmentType equipmentType;

	public float itemCooldown;
	public ItemEffect[] itemEffects;

	[Header("主要 数据")]
	[Tooltip("力量")]
	public int strength;
	[Tooltip("敏捷")]
	public int agility;
	[Tooltip("智力")]
	public int intelligence;
	[Tooltip("活力")]
	public int vitality;

	[Header("攻击 数据")]
	[Tooltip("伤害")]
	public int damage;
	[Tooltip("暴击率")]
	public int critChance;
	[Tooltip("暴击伤害")]
	public int critPower;

	[Header("防御 数据")]
	[Tooltip("最大生命值")]
	public int health;
	[Tooltip("护甲")]
	public int armor;
	[Tooltip("闪避")]
	public int evasion;
	[Tooltip("魔法抗性")]
	public int magicResistance;

	[Header("魔法 数据")]
	public int fireDamage;
	public int iceDamage;
	public int lightingDamage;


	[Header("制作所需材料")]
	public List<InventoryItem> craftingMaterials;

	private int descriptionLength;
	public void Effect(Transform _enemyPosition)
	{
		foreach (var item in itemEffects)
		{
			item.ExecuteEffect(_enemyPosition);
		}
	}

	public void AddModifiers()
	{
		PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

		playerStats.strength.AddModifier(strength);
		playerStats.agility.AddModifier(agility);
		playerStats.intelligence.AddModifier(intelligence);
		playerStats.vitality.AddModifier(vitality);

		playerStats.damage.AddModifier(damage);
		playerStats.critChance.AddModifier(critChance);
		playerStats.critPower.AddModifier(critPower);

		playerStats.maxHealth.AddModifier(health);
		playerStats.armor.AddModifier(armor);
		playerStats.evasion.AddModifier(evasion);
		playerStats.magicResistance.AddModifier(magicResistance);

		playerStats.fireDamage.AddModifier(fireDamage);
		playerStats.iceDamage.AddModifier(iceDamage);
		playerStats.lightingDamage.AddModifier(lightingDamage);
	}

	public void RemoveModifiers()
	{
		PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

		playerStats.strength.RemoveModifier(strength);
		playerStats.agility.RemoveModifier(agility);
		playerStats.intelligence.RemoveModifier(intelligence);
		playerStats.vitality.RemoveModifier(vitality);


		playerStats.damage.RemoveModifier(damage);
		playerStats.critChance.RemoveModifier(critChance);
		playerStats.critPower.RemoveModifier(critPower);


		playerStats.maxHealth.RemoveModifier(health);
		playerStats.armor.RemoveModifier(armor);
		playerStats.evasion.RemoveModifier(evasion);
		playerStats.magicResistance.RemoveModifier(magicResistance);


		playerStats.fireDamage.RemoveModifier(fireDamage);
		playerStats.iceDamage.RemoveModifier(iceDamage);
		playerStats.lightingDamage.RemoveModifier(lightingDamage);
	}

	public override string GetDescription()
	{
		sb.Length = 0;
		descriptionLength = 0;

		AddItemDescription(strength, "力量");
		AddItemDescription(agility, "敏捷");
		AddItemDescription(intelligence, "智力");
		AddItemDescription(vitality, "活力");

		AddItemDescription(damage, "伤害");
		AddItemDescription(critChance, "暴击率");
		AddItemDescription(critPower, "暴击伤害");

		AddItemDescription(health, "生命值");
		AddItemDescription(evasion, "闪避");
		AddItemDescription(armor, "护甲");
		AddItemDescription(magicResistance, "魔法抗性");

		AddItemDescription(fireDamage, "火焰伤害");
		AddItemDescription(iceDamage, "冰冻伤害");
		AddItemDescription(lightingDamage, "雷电伤害");

		for (int i = 0; i < itemEffects.Length; i++)
		{
			if (itemEffects[i].effectDescription.Length > 0)
			{
				sb.AppendLine();
				sb.AppendLine();
				sb.AppendLine("唯一效果: " + itemEffects[i].effectDescription);
				descriptionLength++;
			}
		}

		if (descriptionLength < 5)
		{
			for (int i = 0; i < 5 - descriptionLength; i++)
			{
				sb.AppendLine();
				sb.Append("");
			}
		}

		return sb.ToString();
	}

	private void AddItemDescription(int _value, string _name)
	{
		if (_value != 0)
		{
			if (sb.Length > 0)
				sb.AppendLine();

			if (_value > 0)
				sb.Append("+ " + _value + " " + _name);

			descriptionLength++;
		}
	}
	public string GetTypeStringName(EquipmentType _type)
	{
		if (_type == EquipmentType.Weapon)
			return "武器";
		else if (_type == EquipmentType.Armor)
			return "护甲";
		else if (_type == EquipmentType.Amulet)
			return "护身符";
		else if (_type == EquipmentType.Flask)
			return "药瓶";
		else
			return "";
	}
}
