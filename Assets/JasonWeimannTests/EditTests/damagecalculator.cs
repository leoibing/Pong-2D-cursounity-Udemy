using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class damagecalculator
{
	[Test]
	public void Sets_Damage_To_Half_With_50_Percent_Mitigation()
	{
		// ACT
		int finalDamage = DamageCalculator.CalculateDamage(10, 0.5f);

		// ASSERT
		Assert.AreEqual(5, finalDamage);
	}

	[Test]
	public void Calculates_2_Damage_From_10_With_80_Percent_Mitigation()
	{
		// ACT
		int finalDamage = DamageCalculator.CalculateDamage(10, 0.8f);

		// ASSERT
		Assert.AreEqual(2, finalDamage);
	}
}
