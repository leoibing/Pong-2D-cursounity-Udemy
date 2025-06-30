using System.Collections;
using System.Collections.Generic;
using NSubstitute;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;

public class PlayTest
{
	/*[UnityTest]
	public IEnumerator Bola_tem_delay_no_inicio()
	{
		//ARRANGE
		GameObject ballGameObject = new("BolaController");
		BolaController bola = ballGameObject.AddComponent<BolaController>();
		//ACT

		//ASSERT
		yield return new WaitForSeconds(.3f);

	}*/

	/*[UnityTest]
	public IEnumerator Bola_tem_limite_Horizontal_positivo()
	{
		//ARRANGE

		//ACT

		//ASSERT
		yield return null;
	}

	[UnityTest]
	public IEnumerator Bola_tem_limite_Horizontal_negativo()
	{
		//ARRANGE

		//ACT

		//ASSERT
		yield return null;
	}

	[UnityTest]
	public IEnumerator Bola_faz_audio()
	{
		//ARRANGE

		//ACT

		//ASSERT
		yield return null;
	}*/

	//Raquetes

	//private RaqueteController _handler = new();

	/*[UnityTest]
	public IEnumerator Raquete1_sobe_com_W()
	{
		// increase timeScale to execute the test quickly
		Time.timeScale = 20f;

		(GameObject left) = _handler.CreatePaddles();
		PaddleManager pm = left.GetComponent<RaqueteController>();

		// move paddle up
		float startY = left.transform.position.y;
		float time = 0f;
		while (time < 1)
		{
			pm.MoveUp();
			time += Time.fixedDeltaTime;
			yield return null;
		}

		Assert.Greater(left.transform.position.y, startY);

		// reset timeScale
		Time.timeScale = 1f;
		yield return null;
	}*/

	/*[UnityTest]
	public IEnumerator Raquete1_desce_com_S()
	{
		//ARRANGE

		//ACT

		//ASSERT
		yield return null;
	}

	[UnityTest]
	public IEnumerator Raquete2_sobe_com_cima()
	{
		//ARRANGE

		//ACT

		//ASSERT
		yield return null;
	}

	[UnityTest]
	public IEnumerator Raquete2_desce_com_baixo()
	{
		//ARRANGE

		//ACT

		//ASSERT
		yield return null;
	}*/
}
