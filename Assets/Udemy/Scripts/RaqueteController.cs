using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IRaqueteController
{
	//Vector3 minhaPosicao { get; }
	float meuY { get; }
	float velocidade { get; }
	float meuLimite { get; }
	bool player1 { get; }
	bool automatico { get; }
	Transform transformBola { get; }

	void Start();
	void Update();
}

public class RaqueteController : MonoBehaviour//, IRaqueteController
{
	public Vector3 minhaPosicao;
	public float meuY;
	public float velocidade = 5f;
	public float meuLimite = 3.5f;
	public bool player1;
	public bool automatico; //Player2 IA
	public Transform transformBola;

	public void Start()
    {
		minhaPosicao = transform.position;

		if (CompareTag("Player"))
		{
			player1 = true;
			automatico = false;
		}
		else if (CompareTag("Player2"))
		{
			player1 = false;
		}
	}

    public void Update()
    {
		minhaPosicao.y = meuY;

		transform.position = minhaPosicao;

		float deltaVelocidade = velocidade * Time.deltaTime;

		if(!automatico)
		{
			if (player1)
			{
				if (Input.GetKey(KeyCode.W))
				{
					meuY += deltaVelocidade;
				}

				if (Input.GetKey(KeyCode.S))
				{
					meuY -= deltaVelocidade;
				}
			}
			else
			// Player2
			{
				if (Input.GetKey(KeyCode.UpArrow))
				{
					meuY += deltaVelocidade;
				}

				if (Input.GetKey(KeyCode.DownArrow))
				{
					meuY -= deltaVelocidade;
				}
				// Ativar automatico
				else if (Input.GetKeyDown(KeyCode.Return))
				{
					automatico = true;
				}
			}
		}
		else
		// automatico
		{
			// Desativar automatico
			if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow))
			{
				automatico = false;
			}

			//meuY = transformBola.position.y;
			meuY = Mathf.Lerp(meuY, transformBola.position.y, 0.02f);
		}

		if (meuY < -meuLimite)
		{
			meuY = -meuLimite;
		}
		else if (meuY > meuLimite)
		{
			meuY = meuLimite;
		}

		if (automatico || !player1)
			Debug.Log("transformBola.position.y" + transformBola.position.y);
	}
}
