using NUnit.Framework;
using Moq;
using Pong;
using NSubstitute;
namespace Tests
{

	public class ScoreTests
	{
		private readonly GameHandler _handler = new();

		[Test]
		public void ShouldScoreLeft_DevePontuarAEsquerda()
		{
			_handler.scoreLeft = 0;
			_handler.scoreRight = 0;

			_handler.ScorePoint(true);

			Assert.AreEqual(_handler.scoreLeft, 1, "not: _handler.scoreLeft, 1");
			Assert.AreEqual(_handler.scoreRight, 0, "not: _handler.scoreRight, 0");
		}

		[Test]
		public void ShouldScoreRight_DevePontuarADireita()
		{
			_handler.scoreLeft = 0;
			_handler.scoreRight = 0;

			_handler.ScorePoint(false);

			Assert.AreEqual(_handler.scoreLeft, 0, "not: _handler.scoreLeft, 0");
			Assert.AreEqual(_handler.scoreRight, 1, "not: _handler.scoreRight, 1");
		}

	}

}

namespace Tests
{
	public class ScoreTests4
	{
		private readonly IGameHandler _handler = new GameHandler();

		[Test]
		public void ShouldScoreLeft_DevePontuarAEsquerda()
		{
			_handler.scoreLeft = 0;
			_handler.scoreRight = 0;

			_handler.ScorePoint(true);

			Assert.AreEqual(_handler.scoreLeft, 1, "scoreLeft is not 1");
			Assert.AreEqual(_handler.scoreRight, 0, "scoreRight is not 0");
		}

		[Test]
		public void ShouldScoreRight_DevePontuarADireita()
		{
			_handler.scoreLeft = 0;
			_handler.scoreRight = 0;

			_handler.ScorePoint(false);

			Assert.AreEqual(_handler.scoreLeft, 0, "scoreLeft is not 0");
			Assert.AreEqual(_handler.scoreRight, 1, "scoreRight is not 1");
		}
	}
}

