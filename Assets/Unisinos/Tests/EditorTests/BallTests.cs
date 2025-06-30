using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using NSubstitute;
using Moq;
using Pong;

namespace Tests
{

	public class BallTests
	{
		private readonly GameHandler _handler = new();

		[Test]
		public void ShouldInitializeBall_DeveInicializarBola()
		{
			GameObject ballObj = new();
			Rigidbody2D ball = ballObj.AddComponent<Rigidbody2D>();

			_handler.InitializeBall(ball);

			Assert.AreEqual(ball.transform.position, Vector3.zero, "The ball not is in the middle of the screen");
			Assert.AreNotEqual(ball.velocity, Vector2.zero, "That it has a null velocity");
		}

	}

}

namespace Tests
{
	public class BallTests3
	{
		private readonly IGameHandler _handler = new GameHandler();

		[Test]
		public void ShouldInitializeBall_DeveInicializarBola()
		{
			GameObject ballObj = new GameObject();
			Rigidbody2D ball = ballObj.AddComponent<Rigidbody2D>();

			_handler.InitializeBall(ball);

			Assert.AreEqual(Vector3.zero, ball.transform.position, "The ball is not in the middle of the screen");
			Assert.AreNotEqual(Vector2.zero, ball.velocity, "The ball has a null velocity");
		}
	}
}

