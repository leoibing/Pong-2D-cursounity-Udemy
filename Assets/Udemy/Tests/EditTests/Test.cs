using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class Test
{
	// Bola
	GameObject[] ball = GameObject.FindGameObjectsWithTag("Ball");

	[Test]
    public void B_Uma_Bola_cs_existe()
	{
		var bola = GameObject.FindObjectsOfType<BolaController>();
		Assert.AreEqual(1, bola.Length);
	}

	[Test]
	public void B_Uma_Bola_Tag_existe()
	{
		Assert.AreEqual(1, ball.Length);
	}

	// Raquetes
	RaqueteController[] raquetes = GameObject.FindObjectsOfType<RaqueteController>();
	GameObject[] player = GameObject.FindGameObjectsWithTag("Player");
	GameObject[] player2 = GameObject.FindGameObjectsWithTag("Player2");

	[Test]
	public void R_2_Raquetes_cs_existem()
	{
		Assert.AreEqual(2, raquetes.Length);
	}

	[Test]
	public void Raquete_1_Tag_existe()
	{
		Assert.AreEqual(1, player.Length);
	}

	[Test]
	public void Raquete_2_Tag_existe()
	{
		Assert.AreEqual(1, player2.Length);
	}

	/*[Test]
	public void Raquetes_tem_limite_positivo()
	{
		//ARRANGE
		
		//ACT

		//ASSERT
	}

	[Test]
	public void Raquetes_tem_limite_negativo()
	{
		//ARRANGE

		//ACT

		//ASSERT
	}

	[Test]
	public void Raquete1_eh_Player1()
	{
		//ARRANGE

		//ACT

		//ASSERT
	}

	[Test]
	public void Raquete2_nao_eh_Player1()
	{
		//ARRANGE

		//ACT

		//ASSERT
	}*/

	//ETC
	[Test]
	public void Z_MainCamera_existe()
	{
		var cam = GameObject.FindGameObjectsWithTag("MainCamera");
		Assert.AreEqual(1, cam.Length);
	}
	
	//[SetUp]
	//public void SetUp()
	//{
		GameObject[] teto = GameObject.FindGameObjectsWithTag("Roof");
		GameObject[] chao = GameObject.FindGameObjectsWithTag("Floor");
	//}

	[Test]
	public void Teto_existe()
	{
		Assert.AreEqual(1, teto.Length, "teto nao existe");
	}

	[Test]
	public void Chao_existe()
	{
		Assert.AreEqual(1, chao.Length, "Chao nao existe");
	}
}
