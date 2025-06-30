using UnityEngine;

public class Character : MonoBehaviour, ICharacter
{
	public Inventory Inventory { get; set; }
	public int Health { get; set; }
	public int Level { get; }

	public void OnItemEquipped(Item item)
	{
		Debug.Log($"You equiped the {item} in {item.EquipSlot}");
	}
}

public interface ICharacter
{
	Inventory Inventory { get; }
	int Health { get; }
	int Level { get; }

	void OnItemEquipped(Item item);
}
