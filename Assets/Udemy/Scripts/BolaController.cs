using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public interface IBolaController
{
	public Rigidbody2D meuRB { get; }
	//public Vector2 minhaVelocidade { get; }
	public float velocidade { get; }
	public float limiteHorizontal { get; }
	public float delay { get; }
	public AudioClip boing { get; }
	public Transform transformCamera { get; }
	public bool jogoIniciado { get; }

	void Start();
	void Update();
	void OnCollisionEnter2D(Collision2D collision);
}

public class BolaController : MonoBehaviour//, IBolaController
{
	public Rigidbody2D meuRB;
	public Vector2 minhaVelocidade;
	public float velocidade = 5f;
	public float limiteHorizontal = 10f;
	public float delay = 1f;
	public AudioClip boing;
	public Transform transformCamera;
	public bool jogoIniciado = false;

	public void Start()
    {
		int direcao = Random.Range(0, 4);
		Debug.Log("direcao da bola " + direcao);

		if (direcao == 0)
		{
			minhaVelocidade.x = velocidade;
			minhaVelocidade.y = velocidade;
		}
		else if (direcao == 1)
		{
			minhaVelocidade.x = -velocidade;
			minhaVelocidade.y = velocidade;
		}
		else if (direcao == 2)
		{
			minhaVelocidade.x = -velocidade;
			minhaVelocidade.y = -velocidade;
		}
		else
		{
			minhaVelocidade.x = velocidade;
			minhaVelocidade.y = -velocidade;
		}

		meuRB.velocity = minhaVelocidade;
	}

    public void Update()
    {
		delay -= Time.deltaTime;

		if(delay <= 0 && !jogoIniciado)
		{
			jogoIniciado = true;
		}

		if (transform.position.x > limiteHorizontal || transform.position.x < -limiteHorizontal)
		{
			SceneManager.LoadScene("Jogo");
		}
    }

	public void OnCollisionEnter2D(Collision2D collision)
	{
		AudioSource.PlayClipAtPoint(boing, transformCamera.position);
	}
}
