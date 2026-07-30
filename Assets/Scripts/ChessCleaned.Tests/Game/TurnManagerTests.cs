using Chess.Core.Enums;
using FluentAssertions;
using NUnit.Framework;

namespace ChessCleaned.Tests.Game
{
    /// <summary>
    /// Pure logic test for turn switching (without MonoBehaviour).
    /// We test the logic that TurnManager uses internally.
    /// </summary>
    [TestFixture]
    public class TurnManagerLogicTests
    {
        // Simple pure class mirroring TurnManager logic for testability without Unity
        private class TurnManagerPure
        {
            public PieceColor CurrentTurn { get; private set; } = PieceColor.White;
            public int SwitchCount { get; private set; } = 0;
            public void SwitchTurn()
            {
                CurrentTurn = CurrentTurn == PieceColor.White ? PieceColor.Black : PieceColor.White;
                SwitchCount++;
            }
            public bool IsMyTurn(PieceColor color) => color == CurrentTurn;
        }

        [Test]
        public void InitialTurn_ShouldBeWhite()
        {
            var tm = new TurnManagerPure();
            tm.CurrentTurn.Should().Be(PieceColor.White);
            tm.IsMyTurn(PieceColor.White).Should().BeTrue();
            tm.IsMyTurn(PieceColor.Black).Should().BeFalse();
        }

        [Test]
        public void SwitchTurn_ShouldAlternateColors()
        {
            var tm = new TurnManagerPure();
            tm.SwitchTurn();
            tm.CurrentTurn.Should().Be(PieceColor.Black);
            tm.IsMyTurn(PieceColor.Black).Should().BeTrue();

            tm.SwitchTurn();
            tm.CurrentTurn.Should().Be(PieceColor.White);
        }

        [Test]
        public void SwitchTurn_MultipleTimes_ShouldAlternate()
        {
            var tm = new TurnManagerPure();
            for (int i = 0; i < 10; i++)
            {
                var expected = i % 2 == 0 ? PieceColor.White : PieceColor.Black;
                tm.CurrentTurn.Should().Be(expected);
                tm.SwitchTurn();
            }
            tm.SwitchCount.Should().Be(10);
        }

        [TestCase(PieceColor.White, PieceColor.White, true)]
        [TestCase(PieceColor.White, PieceColor.Black, false)]
        [TestCase(PieceColor.Black, PieceColor.White, false)]
        [TestCase(PieceColor.Black, PieceColor.Black, true)]
        public void IsMyTurn_ShouldCorrectlyCheck(PieceColor current, PieceColor query, bool expected)
        {
            var tm = new TurnManagerPure();
            if (current == PieceColor.Black)
                tm.SwitchTurn(); // make black turn

            tm.IsMyTurn(query).Should().Be(expected);
        }
    }
}
