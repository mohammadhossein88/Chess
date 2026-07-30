using System.Linq;
using Chess.Core.Enums;
using Chess.Core.ValueObjects;
using Chess.Pieces.MoveStrategies;
using ChessCleaned.Tests.Fakes;
using FluentAssertions;
using NUnit.Framework;

namespace ChessCleaned.Tests.Pieces.MoveStrategies
{
    [TestFixture]
    public class KingMoveStrategyTests
    {
        private FakeBoard _board;
        private KingMoveStrategy _strategy;

        [SetUp]
        public void SetUp()
        {
            _board = new FakeBoard();
            _strategy = new KingMoveStrategy();
        }

        [Test]
        public void King_FromE1_ShouldHave5Moves()
        {
            // E1 (4,0) -> D1,E2,F1,D2,F2
            var pos = new BoardPosition(File.E, Rank.One);
            var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();

            moves.Should().HaveCount(5);
            moves.Should().Contain(new BoardPosition(File.D, Rank.One));
            moves.Should().Contain(new BoardPosition(File.F, Rank.One));
            moves.Should().Contain(new BoardPosition(File.D, Rank.Two));
            moves.Should().Contain(new BoardPosition(File.E, Rank.Two));
            moves.Should().Contain(new BoardPosition(File.F, Rank.Two));
        }

        [Test]
        public void King_FromE4_Center_ShouldHave8Moves()
        {
            var pos = new BoardPosition(File.E, Rank.Four);
            var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();
            moves.Should().HaveCount(8);
        }

        [Test]
        public void King_FromA1_Corner_ShouldHave3Moves()
        {
            var pos = new BoardPosition(File.A, Rank.One);
            var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();
            moves.Should().HaveCount(3);
            moves.Should().Contain(new BoardPosition(File.A, Rank.Two));
            moves.Should().Contain(new BoardPosition(File.B, Rank.One));
            moves.Should().Contain(new BoardPosition(File.B, Rank.Two));
        }

        [Test]
        public void King_FromH8_Corner_ShouldHave3Moves()
        {
            var pos = new BoardPosition(File.H, Rank.Eight);
            var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();
            moves.Should().HaveCount(3);
        }

        [Test]
        public void King_BlockedByAlly_ShouldNotIncludeThoseSquares()
        {
            var pos = new BoardPosition(File.E, Rank.Four);
            _board.PlacePiece(new BoardPosition(File.E, Rank.Five), PieceColor.White);
            _board.PlacePiece(new BoardPosition(File.D, Rank.Four), PieceColor.White);

            var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();

            moves.Should().NotContain(new BoardPosition(File.E, Rank.Five));
            moves.Should().NotContain(new BoardPosition(File.D, Rank.Four));
            moves.Should().HaveCount(6); // 8-2
        }

        [Test]
        public void King_CanCaptureEnemy()
        {
            var pos = new BoardPosition(File.E, Rank.Four);
            _board.PlacePiece(new BoardPosition(File.E, Rank.Five), PieceColor.Black);

            var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();

            moves.Should().Contain(new BoardPosition(File.E, Rank.Five));
        }

        [Test]
        public void King_ShouldNeverGenerateOwnPosition()
        {
            var pos = new BoardPosition(File.E, Rank.Four);
            var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board);
            moves.Should().NotContain(pos);
        }
    }
}
