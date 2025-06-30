using NUnit.Framework;
using UnityEngine;
using Moq;
using NSubstitute;
using UnityEngine.TestTools;
using Pong;

namespace Tests
{

	public class PaddleTests
	{
		private readonly GameHandler _handler = new();

		[Test]
		public void ShouldCreatePaddles_DeveCriarRaquetes()
		{
			(GameObject left, GameObject right) = _handler.CreatePaddles();

			Assert.IsNotNull(left, "not: left");
			Assert.IsNotNull(right, "not: right");
		}

		[Test]
		public void ShouldPlacePaddles_DevePosicionarRaquetes()
		{
			(GameObject left, GameObject right) = _handler.CreatePaddles();

			Assert.AreEqual(left.transform.position.x, -8, "not: left.transform.position.x, -8");
			Assert.AreEqual(right.transform.position.x, 8, "not right.transform.position.x, 8");
		}

		[Test]
		public void ShouldInitializePaddles_DeveInicializarRaquetes()  // ERROR
		{
			(GameObject left, GameObject right) = _handler.CreatePaddles();

			PaddleManager leftPm = left.GetComponent<PaddleManager>();
			PaddleManager rightPm = right.GetComponent<PaddleManager>();

			Assert.IsNotNull(leftPm, "not:leftPm");
			Assert.IsNotNull(rightPm, "not: rightPm");
			Assert.IsTrue(leftPm.isLeft, "not: leftPm.isLeft");
			Assert.IsFalse(rightPm.isLeft, "not: rightPm.isLeft");
		}

	}

}

namespace Tests
{
	public class PaddleTests3
	{
		private readonly IGameHandler _handler = new GameHandler();

		[Test]
		public void ShouldCreatePaddles_DeveCriarRaquetes()
		{
			(GameObject left, GameObject right) = _handler.CreatePaddles();

			Assert.IsNotNull(left, "left is null");
			Assert.IsNotNull(right, "right is null");
		}

		[Test]
		public void ShouldPlacePaddles_DevePosicionarRaquetes()
		{
			(GameObject left, GameObject right) = _handler.CreatePaddles();

			Assert.AreEqual(left.transform.position.x, -8, "left is not at x = -8");
			Assert.AreEqual(right.transform.position.x, 8, "right is not at x = 8");
		}

		[Test]
		public void ShouldInitializePaddles_DeveInicializarRaquetes()
		{
			(GameObject left, GameObject right) = _handler.CreatePaddles();

			IPaddleManager leftPm = left.GetComponent<IPaddleManager>();
			IPaddleManager rightPm = right.GetComponent<IPaddleManager>();

			Assert.IsNotNull(leftPm, "leftPm is null");
			Assert.IsNotNull(rightPm, "rightPm is null");
			Assert.IsTrue(leftPm.isLeft, "leftPm.isLeft is false");
			Assert.IsFalse(rightPm.isLeft, "rightPm.isLeft is true");
		}
	}
}

namespace Tests
{
	public class PaddleMockTests
	{
		private IGameHandler _handler;

		[SetUp]
		public void SetUp()
		{
			_handler = Mock.Of<IGameHandler>();
		}

		[Test]
		public void ShouldCreatePaddles_DeveCriarRaquetes()
		{
			// Arrange
			(GameObject left, GameObject right) expectedPaddles = (new GameObject(), new GameObject());

			Mock.Get(_handler).Setup(h => h.CreatePaddles()).Returns(expectedPaddles);

			// Act
			(GameObject left, GameObject right) actualPaddles = _handler.CreatePaddles();

			// Assert
			Assert.AreEqual(expectedPaddles.left, actualPaddles.left, "left is not equal");
			Assert.AreEqual(expectedPaddles.right, actualPaddles.right, "right is not equal");
		}
		
	}
}
