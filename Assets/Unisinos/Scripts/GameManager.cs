using UnityEngine;
using UnityEngine.UI;
// GameManager e GameHandler
namespace Pong
{

	public interface IGameManager
	{
		void ScorePoint(bool isLeft);
	}

	public class GameManager : MonoBehaviour, IGameManager
	{
		public static GameManager instance;

		[SerializeField] public Rigidbody2D _ball;
		[SerializeField] public Text _scoreLeftText;
		[SerializeField] public Text _scoreRightText;

		public GameHandler _funcs;

		public void Start()
		{
			instance = this;

			_funcs = new GameHandler();

			_funcs.CreatePaddles();
			_funcs.InitializeBall(_ball);
		}

		public void ScorePoint(bool left)
		{
			_funcs.ScorePoint(left);
			_scoreLeftText.text = _funcs.scoreLeft.ToString();
			_scoreRightText.text = _funcs.scoreRight.ToString();
			_funcs.InitializeBall(_ball);
		}
	}

	public interface IGameHandler
	{
		int scoreLeft { get; set; }
		int scoreRight { get; set; }

		(GameObject, GameObject) CreatePaddles();
		void InitializeBall(Rigidbody2D ball);
		void ScorePoint(bool isLeft);
	}


	public class GameHandler : IGameHandler
	{
		private GameObject _paddlePrefab;
		public GameObject PaddlePrefab
		{
			get
			{
				if (_paddlePrefab == null)
					_paddlePrefab = Resources.Load<GameObject>("Prefabs/Paddle");
				return _paddlePrefab;
			}
		}

		public int scoreLeft { get; set; }
		public int scoreRight { get; set; }

		public (GameObject, GameObject) CreatePaddles()
		{
			GameObject left = Object.Instantiate(PaddlePrefab);
			left.transform.position = new Vector2(-8, 0);
			left.GetComponent<PaddleManager>().isLeft = true;

			GameObject right = Object.Instantiate(PaddlePrefab);
			right.transform.position = new Vector2(8, 0);
			right.GetComponent<PaddleManager>().isLeft = false;

			return (left, right);
		}

		public void InitializeBall(Rigidbody2D ball)
		{
			ball.transform.position = Vector2.zero;
			float angle = Random.Range(0, 15f) * Mathf.Deg2Rad;
			float r = Random.Range(0f, 1f);
			if (r < 0.25f)
				angle = 180f - angle;
			else if (r < 0.5f)
				angle += 180f;
			else if (r < 0.75f)
				angle = 360f - angle;
			float strength = 10f;
			ball.velocity = new Vector2(
				strength * Mathf.Cos(angle),
				strength * Mathf.Sin(angle));

			Debug.Log("angle ball " + angle);
			Debug.Log("angle ball r " + r);
		}

		public void ScorePoint(bool left)
		{
			if (left)
			{
				scoreLeft++;
				Debug.Log("scoreLeft " + scoreLeft);
			}
			else
			{
				scoreRight++;
				Debug.Log("scoreRight " + scoreRight);
			}
		}
	}
}
