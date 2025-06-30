using System.Collections;
using System.Collections.Generic;
using NSubstitute;
using NUnit.Framework;
using UnityEngine;

public class inventory
{
	[Test]
	public void Only_allows_one_chest_to_be_equipped_at_a_time()
	{
		//ARRANGE
		ICharacter character = Substitute.For<ICharacter>();
		Inventory inventory = new(character);
		Item chest1 = new() { EquipSlot = EquipSlots.Chest };
		Item chest2 = new() { EquipSlot = EquipSlots.Chest };

		//ACT
		inventory.EquipItem(chest1);
		inventory.EquipItem(chest2);

		//ASSERT
		Item equippedItem = inventory.GetItem(EquipSlots.Chest);
		Assert.AreEqual(chest2, equippedItem);
	}

	[Test]
	public void Tells_character_when_an_item_is_equipped_succefully()
	{
		//ARRANGE
		ICharacter character = Substitute.For<ICharacter>();
		Inventory inventory = new(character);
		Item chest1 = new() { EquipSlot = EquipSlots.Chest };

		//ACT
		inventory.EquipItem(chest1);

		//ASSERT
		character.Received().OnItemEquipped(chest1);
	}

}
