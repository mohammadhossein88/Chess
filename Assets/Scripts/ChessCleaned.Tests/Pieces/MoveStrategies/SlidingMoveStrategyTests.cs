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
    public class SlidingMoveStrategyTests
    {
        private FakeBoard _board;

        [SetUp]
        public void SetUp()
        {
            _board = new FakeBoard();
        }

        // --- Rook ---

        [Test]
        public void Rook_FromD4_EmptyBoard_ShouldHave14Moves()
        {
            var rookPos = new BoardPosition(File.D, Rank.Four);
            var strategy = SlidingMoveStrategy.RookDirections();

            var moves = strategy.GenerateMoves(rookPos, PieceColor.White, _board).ToList();

            moves.Should().HaveCount(14);
            moves.Should().Contain(new BoardPosition(File.D, Rank.One));
            moves.Should().Contain(new BoardPosition(File.D, Rank.Eight));
            moves.Should().Contain(new BoardPosition(File.A, Rank.Four));
            moves.Should().Contain(new BoardPosition(File.H, Rank.Four));
            // Should NOT contain own square
            moves.Should().NotContain(rookPos);
        }

        [Test]
        public void Rook_BlockedByAlly_ShouldStopBeforeAlly()
        {
            var rookPos = new BoardPosition(File.D, Rank.Four);
            var allyPos = new BoardPosition(File.D, Rank.Six);
            _board.PlacePiece(allyPos, PieceColor.White);
            var strategy = SlidingMoveStrategy.RookDirections();

            var moves = strategy.GenerateMoves(rookPos, PieceColor.White, _board).ToList();

            moves.Should().Contain(new BoardPosition(File.D, Rank.Five)); // one before ally
            moves.Should().NotContain(new BoardPosition(File.D, Rank.Six)); // ally square blocked
            moves.Should().NotContain(new BoardPosition(File.D, Rank.Seven)); // beyond ally
        }

        [Test]
        public void Rook_BlockedByEnemy_ShouldIncludeEnemyButStopAfter()
        {
            var rookPos = new BoardPosition(File.D, Rank.Four);
            var enemyPos = new BoardPosition(File.D, Rank.Six);
            _board.PlacePiece(enemyPos, PieceColor.Black);
            var strategy = SlidingMoveStrategy.RookDirections();

            var moves = strategy.GenerateMoves(rookPos, PieceColor.White, _board).ToList();

            moves.Should().Contain(new BoardPosition(File.D, Rank.Five));
            moves.Should().Contain(new BoardPosition(File.D, Rank.Six)); // capture
            moves.Should().NotContain(new BoardPosition(File.D, Rank.Seven)); // should stop
        }

        [Test]
        public void Rook_FromCornerA1_ShouldHave14Moves()
        {
            var pos = new BoardPosition(File.A, Rank.One);
            var strategy = SlidingMoveStrategy.RookDirections();

            var moves = strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();

            moves.Should().HaveCount(14);
        }

        // --- Bishop ---

        [Test]
        public void Bishop_FromC1_EmptyBoard_ShouldHave7Moves()
        {
            var pos = new BoardPosition(File.C, Rank.One);
            var strategy = SlidingMoveStrategy.BishopDirections();

            var moves = strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();

            moves.Should().HaveCount(7);
            // Up-right diagonal
            moves.Should().Contain(new BoardPosition(File.D, Rank.Two));
            moves.Should().Contain(new BoardPosition(File.E, Rank.Three));
            moves.Should().Contain(new BoardPosition(File.F, Rank.Four));
            moves.Should().Contain(new BoardPosition(File.G, Rank.Five));
            moves.Should().Contain(new BoardPosition(File.H, Rank.Six));
            // Up-left
            moves.Should().Contain(new BoardPosition(File.B, Rank.Two));
            moves.Should().Contain(new BoardPosition(File.A, Rank.Three));
        }

        [Test]
        public void Bishop_BlockedByAlly_ShouldNotIncludeOrPassAlly()
        {
            var pos = new BoardPosition(File.C, Rank.One);
            _board.PlacePiece(new BoardPosition(File.D, Rank.Two), PieceColor.White);
            var strategy = SlidingMoveStrategy.BishopDirections();

            var moves = strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();

            moves.Should().NotContain(new BoardPosition(File.D, Rank.Two));
            moves.Should().NotContain(new BoardPosition(File.E, Rank.Three));
            moves.Should().Contain(new BoardPosition(File.B, Rank.Two)); // other diagonal still free
        }

        // --- Queen ---

        [Test]
        public void Queen_FromD4_EmptyBoard_ShouldHave27Moves()
        {
            var pos = new BoardPosition(File.D, Rank.Four);
            var strategy = SlidingMoveStrategy.QueenDirections();

            var moves = strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();

            // Rook: 14 + Bishop: D4 bishop has 13? Let's compute: D4 bishop moves = 
            // A1,B2,C3,E5,F6,G7,H8 (7) + H8? Actually list: up-right 4, up-left 3, down-right 3, down-left 3 =13. So 14+13=27
            moves.Should().HaveCount(27);
        }

        [Test]
        public void Queen_FromCenter_ShouldNotGenerateOwnPosition()
        {
            var pos = new BoardPosition(File.E, Rank.Four);
            var strategy = SlidingMoveStrategy.QueenDirections();
            var moves = strategy.GenerateMoves(pos, PieceColor.White, _board);
            moves.Should().NotContain(pos);
        }

        [Test]
        public void Sliding_ShouldNeverGenerateOffBoard()
        {
            var pos = new BoardPosition(File.H, Rank.Eight);
            var strategy = SlidingMoveStrategy.QueenDirections();
            var moves = strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();

            foreach (var m in moves)
            {
                BoardPosition.IsValid((int)m.File, (int)m.Rank).Should().BeTrue($"move {m} should be inside board");
            }
        }
    }
}
