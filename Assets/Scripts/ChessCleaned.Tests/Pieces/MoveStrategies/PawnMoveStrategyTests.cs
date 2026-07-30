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
    public class PawnMoveStrategyTests
    {
        private FakeBoard _board;
        private PawnMoveStrategy _strategy;

        [SetUp]
        public void SetUp()
        {
            _board = new FakeBoard();
            _strategy = new PawnMoveStrategy();
        }

        [Test]
        public void WhitePawn_FromE2_EmptyBoard_ShouldHaveE3AndE4()
        {
            var pos = new BoardPosition(File.E, Rank.Two);
            var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();

            moves.Should().HaveCount(2);
            moves.Should().Contain(new BoardPosition(File.E, Rank.Three));
            moves.Should().Contain(new BoardPosition(File.E, Rank.Four));
        }

        [Test]
        public void WhitePawn_FromE3_NotStartingRank_ShouldHaveOnlyE4()
        {
            var pos = new BoardPosition(File.E, Rank.Three);
            var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();

            moves.Should().HaveCount(1);
            moves.Should().Contain(new BoardPosition(File.E, Rank.Four));
        }

        [Test]
        public void BlackPawn_FromE7_EmptyBoard_ShouldHaveE6AndE5()
        {
            var pos = new BoardPosition(File.E, Rank.Seven);
            var moves = _strategy.GenerateMoves(pos, PieceColor.Black, _board).ToList();

            moves.Should().HaveCount(2);
            moves.Should().Contain(new BoardPosition(File.E, Rank.Six));
            moves.Should().Contain(new BoardPosition(File.E, Rank.Five));
        }

        [Test]
        public void WhitePawn_BlockedForward_ShouldHaveNoMoves()
        {
            var pos = new BoardPosition(File.E, Rank.Two);
            _board.PlacePiece(new BoardPosition(File.E, Rank.Three), PieceColor.White);

            var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();
            moves.Should().BeEmpty();
        }

        [Test]
        public void WhitePawn_BlockedAtE4_ShouldHaveOnlyE3()
        {
            var pos = new BoardPosition(File.E, Rank.Two);
            _board.PlacePiece(new BoardPosition(File.E, Rank.Four), PieceColor.White); // block second move
            var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();

            // ForwardOne free, ForwardTwo blocked -> only E3
            moves.Should().Contain(new BoardPosition(File.E, Rank.Three));
            moves.Should().NotContain(new BoardPosition(File.E, Rank.Four));
            moves.Should().HaveCount(1);
        }

        [Test]
        public void WhitePawn_CanCaptureDiagonally()
        {
            var pos = new BoardPosition(File.E, Rank.Four);
            _board.PlacePiece(new BoardPosition(File.D, Rank.Five), PieceColor.Black);
            _board.PlacePiece(new BoardPosition(File.F, Rank.Five), PieceColor.Black);

            var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();

            moves.Should().Contain(new BoardPosition(File.E, Rank.Five)); // forward
            moves.Should().Contain(new BoardPosition(File.D, Rank.Five)); // capture left
            moves.Should().Contain(new BoardPosition(File.F, Rank.Five)); // capture right
            moves.Should().HaveCount(3);
        }

        [Test]
        public void WhitePawn_CannotCaptureAllyDiagonally()
        {
            var pos = new BoardPosition(File.E, Rank.Four);
            _board.PlacePiece(new BoardPosition(File.D, Rank.Five), PieceColor.White); // ally

            var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();

            moves.Should().NotContain(new BoardPosition(File.D, Rank.Five));
        }

        [Test]
        public void WhitePawn_CannotCaptureForward()
        {
            var pos = new BoardPosition(File.E, Rank.Four);
            _board.PlacePiece(new BoardPosition(File.E, Rank.Five), PieceColor.Black); // enemy directly ahead

            var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();

            // Pawn cannot move forward if occupied, even by enemy, without capture rule (forward capture not allowed)
            moves.Should().NotContain(new BoardPosition(File.E, Rank.Five));
            moves.Should().BeEmpty();
        }

        [Test]
        public void WhitePawn_OnEighthRank_ShouldHaveNoForwardMoves()
        {
            var pos = new BoardPosition(File.E, Rank.Eight);
            var moves = _strategy.GenerateMoves(pos, PieceColor.White, _board).ToList();
            moves.Should().BeEmpty(); // off board
        }

        [Test]
        public void BlackPawn_DirectionShouldBeNegative()
        {
            var pos = new BoardPosition(File.E, Rank.Four);
            var moves = _strategy.GenerateMoves(pos, PieceColor.Black, _board).ToList();
            moves.Should().Contain(new BoardPosition(File.E, Rank.Three));
            moves.Should().NotContain(new BoardPosition(File.E, Rank.Five));
        }

        [Test]
        public void Pawn_ShouldNeverGenerateOffBoardPositions()
        {
            var posA = new BoardPosition(File.A, Rank.Two);
            var whiteMoves = _strategy.GenerateMoves(posA, PieceColor.White, _board).ToList();
            foreach (var m in whiteMoves)
                BoardPosition.IsValid((int)m.File, (int)m.Rank).Should().BeTrue();

            var posH = new BoardPosition(File.H, Rank.Seven);
            var blackMoves = _strategy.GenerateMoves(posH, PieceColor.Black, _board).ToList();
            foreach (var m in blackMoves)
                BoardPosition.IsValid((int)m.File, (int)m.Rank).Should().BeTrue();
        }
    }
}
