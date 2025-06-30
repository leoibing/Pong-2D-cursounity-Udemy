using UnityEngine;

namespace Pong
{
	public interface IScoreTrigger
	{
		bool isLeft { get; set; }

		void OnTriggerEnter2D(Collider2D collision);
	}

	public class ScoreTrigger : MonoBehaviour, IScoreTrigger
	{
		[SerializeField]
		private bool _isLeft;

		public bool isLeft
		{
			get { return _isLeft; }
			set { _isLeft = value; }
		}

		public void OnTriggerEnter2D(Collider2D collision)
		{
			GameManager.instance.ScorePoint(!isLeft);
		}
	}
}
