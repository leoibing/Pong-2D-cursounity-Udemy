using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using NSubstitute;
using Moq;
using Pong;
using UnityEngine.UI;

namespace Tests
{
	public class PaddlePlayTests
	{
		private readonly GameHandler _handler = new();

		[UnityTest]
		public IEnumerator ShouldMovePaddleUp_DeveMoverRaqueteParaCima()
		{

			Time.timeScale = 20f;

			(GameObject left, _) = _handler.CreatePaddles();
			PaddleManager pm = left.GetComponent<PaddleManager>();

			float startY = left.transform.position.y;
			float time = 0f;
			while (time < 1)
			{
				pm.MoveUp();
				time += Time.fixedDeltaTime;
				yield return null;
			}

			Assert.Greater(left.transform.position.y, startY);

			Time.timeScale = 1f;
		}
		
		[UnityTest]
		public IEnumerator ShouldMovePaddleDown_DeveMoverRaqueteParaBaixo()
		{
			Time.timeScale = 20f;

			(GameObject left, _) = _handler.CreatePaddles();
			PaddleManager pm = left.GetComponent<PaddleManager>();

			float startY = left.transform.position.y;
			float time = 0f;
			while (time < 1)
			{
				pm.MoveDown();
				time += Time.fixedDeltaTime;
				yield return null;
			}

			Assert.Less(left.transform.position.y, startY);

			Time.timeScale = 1f;
		}

		[UnityTest]
		public IEnumerator ShouldKeepPaddleBelowTop_DeveManterRaqueteAbaixoDoTopo()
		{
			Time.timeScale = 20f;

			(_, GameObject right) = _handler.CreatePaddles();
			PaddleManager pm = right.GetComponent<PaddleManager>();

			float time = 0f;
			while (time < 3)
			{
				pm.MoveUp();
				time += Time.fixedDeltaTime;
				yield return null;
			}

			Assert.LessOrEqual(right.transform.position.y, 4f);

			Time.timeScale = 1f;
		}

		[UnityTest]
		public IEnumerator ShouldKeepPaddleAboveBottom_DeveManterRaqueteAcimaDaBase()
		{
			Time.timeScale = 20f;
			(_, GameObject right) = _handler.CreatePaddles();
			PaddleManager pm = right.GetComponent<PaddleManager>();

			float time = 0f;
			while (time < 3)
			{
				pm.MoveDown();
				time += Time.fixedDeltaTime;
				yield return null;
			}

			Assert.GreaterOrEqual(right.transform.position.y, -4f);

			Time.timeScale = 1f;
		}

	}

}

namespace Tests
{
	public class PaddleMockPlayTests
	{
		private IGameHandler _handler;

		[SetUp]
		public void SetUp()
		{
			_handler = Mock.Of<IGameHandler>();
		}

		[UnityTest]
		public IEnumerator ShouldMovePaddleUp_DeveMoverRaqueteParaCima()
		{
			// Arrange
			Time.timeScale = 20f;
			GameObject leftPaddle = new GameObject();
			PaddleManager pm = leftPaddle.AddComponent<PaddleManager>();
			Mock.Get(_handler).Setup(h => h.CreatePaddles()).Returns((leftPaddle, new GameObject()));

			float startY = leftPaddle.transform.position.y;
			float time = 0f;

			// Act
			while (time < 1)
			{
				pm.MoveUp();
				time += Time.fixedDeltaTime;
				yield return null;
			}

			// Assert
			Assert.Greater(leftPaddle.transform.position.y, startY);

			Time.timeScale = 1f;
		}

		[UnityTest]
		public IEnumerator ShouldMovePaddleDown_DeveMoverRaqueteParaBaixo()
		{
			// Arrange
			Time.timeScale = 20f;
			GameObject leftPaddle = new GameObject();
			PaddleManager pm = leftPaddle.AddComponent<PaddleManager>();
			Mock.Get(_handler).Setup(h => h.CreatePaddles()).Returns((leftPaddle, new GameObject()));

			float startY = leftPaddle.transform.position.y;
			float time = 0f;

			// Act
			while (time < 1)
			{
				pm.MoveDown();
				time += Time.fixedDeltaTime;
				yield return null;
			}

			// Assert
			Assert.Less(leftPaddle.transform.position.y, startY);

			Time.timeScale = 1f;
		}

		[UnityTest]
		public IEnumerator ShouldKeepPaddleBelowTop_DeveManterRaqueteAbaixoDoTopo()
		{
			// Arrange
			Time.timeScale = 20f;
			GameObject rightPaddle = new GameObject();
			PaddleManager pm = rightPaddle.AddComponent<PaddleManager>();
			Mock.Get(_handler).Setup(h => h.CreatePaddles()).Returns((new GameObject(), rightPaddle));

			float time = 0f;

			// Act
			while (time < 3)
			{
				pm.MoveUp();
				time += Time.fixedDeltaTime;
				yield return null;
			}

			// Assert
			Assert.LessOrEqual(rightPaddle.transform.position.y, 4f);

			Time.timeScale = 1f;
		}

		[UnityTest]
		public IEnumerator ShouldKeepPaddleAboveBottom_DeveManterRaqueteAcimaDaBase()
		{
			// Arrange
			Time.timeScale = 20f;
			GameObject rightPaddle = new GameObject();
			PaddleManager pm = rightPaddle.AddComponent<PaddleManager>();
			Mock.Get(_handler).Setup(h => h.CreatePaddles()).Returns((new GameObject(), rightPaddle));

			float time = 0f;

			// Act
			while (time < 3)
			{
				pm.MoveDown();
				time += Time.fixedDeltaTime;
				yield return null;
			}

			// Assert
			Assert.GreaterOrEqual(rightPaddle.transform.position.y, -4f);

			Time.timeScale = 1f;
		}
	}
}
