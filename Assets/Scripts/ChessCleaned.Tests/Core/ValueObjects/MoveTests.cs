using Chess.Core.Enums;
using Chess.Core.ValueObjects;
using FluentAssertions;
using NUnit.Framework;

namespace ChessCleaned.Tests.Core.ValueObjects
{
    [TestFixture]
    public class MoveTests
    {
        [Test]
        public void Constructor_ShouldStoreFromAndTo()
        {
            var from = new BoardPosition(File.E, Rank.Two);
            var to = new BoardPosition(File.E, Rank.Four);

            var move = new Move(from, to, isCapture: false);

            move.From.Should().Be(from);
            move.To.Should().Be(to);
            move.IsCapture.Should().BeFalse();
            move.Promotion.Should().BeNull();
        }

        [Test]
        public void Constructor_WithCapture_ShouldMarkCapture()
        {
            var from = new BoardPosition(File.E, Rank.Five);
            var to = new BoardPosition(File.F, Rank.Six);
            var move = new Move(from, to, isCapture: true);

            move.IsCapture.Should().BeTrue();
        }

        [Test]
        public void Constructor_WithPromotion_ShouldStorePromotionType()
        {
            var from = new BoardPosition(File.E, Rank.Seven);
            var to = new BoardPosition(File.E, Rank.Eight);
            var move = new Move(from, to, promotion: PieceType.Queen);

            move.Promotion.Should().Be(PieceType.Queen);
        }

        [Test]
        public void ToString_ShouldContainFromAndTo()
        {
            var move = new Move(
                new BoardPosition(File.A, Rank.One),
                new BoardPosition(File.A, Rank.Two)
            );

            var str = move.ToString();
            str.Should().Contain("A1");
            str.Should().Contain("A2");
            str.Should().Contain("->");
        }

        [Test]
        public void ToString_WithCapture_ShouldContainCaptureMarker()
        {
            var move = new Move(
                new BoardPosition(File.E, Rank.Five),
                new BoardPosition(File.F, Rank.Six),
                isCapture: true
            );
            move.ToString().Should().Contain("x");
        }
    }
}
