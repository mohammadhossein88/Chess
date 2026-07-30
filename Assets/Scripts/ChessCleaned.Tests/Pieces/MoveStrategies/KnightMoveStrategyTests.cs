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
    public class KnightMoveStrategyTests
    {
        private FakeBoard _board;
        private KnightMoveStrategy _strategy;

        [SetUp]
        public void SetUp()
        {
            _board = new FakeBoard();
            _strategy = new KnightMoveStrategy();
        }

        [Test]
        public void Knight_FromB1_EmptyBoard_ShouldHave3Moves()
        {
            // B1 (1,0) -> offsets: (1,2)=C3, (2,1)=D2, (-1,2)=A3
            var pos = new BoardPosition(File.B, Rank.One);
            var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();

            moves.Should().HaveCount(3);
            moves.Should().Contain(new BoardPosition(File.A, Rank.Three));
            moves.Should().Contain(new BoardPosition(File.C, Rank.Three));
            moves.Should().Contain(new BoardPosition(File.D, Rank.Two));
        }

        [Test]
        public void Knight_FromD4_Center_ShouldHave8Moves()
        {
            var pos = new BoardPosition(File.D, Rank.Four);
            var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();
            moves.Should().HaveCount(8);
        }

        [Test]
        public void Knight_FromA1_Corner_ShouldHave2Moves()
        {
            var pos = new BoardPosition(File.A, Rank.One);
            var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();
            moves.Should().HaveCount(2);
            moves.Should().Contain(new BoardPosition(File.B, Rank.Three));
            moves.Should().Contain(new BoardPosition(File.C, Rank.Two));
        }

        [Test]
        public void Knight_ShouldBeAbleToJumpOverPieces()
        {
            var pos = new BoardPosition(File.D, Rank.Four);
            // Place ally and enemy around knight, blocking all adjacent but knight should still jump
            _board.PlacePiece(new BoardPosition(File.D, Rank.Five), PieceColor.White);
            _board.PlacePiece(new BoardPosition(File.D, Rank.Three), PieceColor.White);
            _board.PlacePiece(new BoardPosition(File.C, Rank.Four), PieceColor.White);
            _board.PlacePiece(new BoardPosition(File.E, Rank.Four), PieceColor.White);

            var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();

            // Still 8 moves because knight jumps
            moves.Should().HaveCount(8);
        }

        [Test]
        public void Knight_BlockedByAlly_ShouldNotIncludeAllySquare()
        {
            var pos = new BoardPosition(File.B, Rank.One);
            _board.PlacePiece(new BoardPosition(File.C, Rank.Three), PieceColor.White); // ally
            var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();

            moves.Should().NotContain(new BoardPosition(File.C, Rank.Three));
            moves.Should().HaveCount(2); // A3, D2
        }

        [Test]
        public void Knight_CanCaptureEnemy()
        {
            var pos = new BoardPosition(File.B, Rank.One);
            _board.PlacePiece(new BoardPosition(File.C, Rank.Three), PieceColor.Black); // enemy
            var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();

            moves.Should().Contain(new BoardPosition(File.C, Rank.Three));
        }

        [Test]
        public void Knight_ShouldNeverGenerateOffBoard()
        {
            for (int f = 0; f < 8; f++)
            for (int r = 0; r < 8; r++)
            {
                var pos = new BoardPosition(f, r);
                var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board);
                foreach (var m in moves)
                {
                    BoardPosition.IsValid((int)m.File, (int)m.Rank).Should().BeTrue();
                }
            }
        }
    }
}
