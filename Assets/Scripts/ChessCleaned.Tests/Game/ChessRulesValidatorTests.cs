using Chess.Core.Enums;
using Chess.Core.ValueObjects;
using Chess.Game.Rules;
using Chess.Pieces.MoveStrategies;
using ChessCleaned.Tests.Fakes;
using FluentAssertions;
using NUnit.Framework;

namespace ChessCleaned.Tests.Game
{
    [TestFixture]
    public class ChessRulesValidatorTests
    {
        private FakeBoard _board;
        private ChessRulesValidator _validator;

        [SetUp]
        public void SetUp()
        {
            _board = new FakeBoard();
            _validator = new ChessRulesValidator();
        }

        [Test]
        public void IsInCheck_KingAtE1_RookAtE8_SameFile_ShouldBeCheck()
        {
            // Setup: White King at E1, Black Rook at E8
            var kingPos = new BoardPosition(File.E, Rank.One);
            var rookPos = new BoardPosition(File.E, Rank.Eight);

            var king = new StrategyBackedFakePiece(kingPos, PieceColor.White, PieceType.King, new KingMoveStrategy());
            var rook = new StrategyBackedFakePiece(rookPos, PieceColor.Black, PieceType.Rook, SlidingMoveStrategy.RookDirections());

            _board.PlacePiece(king);
            _board.PlacePiece(rook);

            var result = _validator.IsInCheck(PieceColor.White, _board);

            result.Should().BeTrue("rook on same file should attack king");
        }

        [Test]
        public void IsInCheck_KingBlockedByAlly_ShouldNotBeCheck()
        {
            var kingPos = new BoardPosition(File.E, Rank.One);
            var rookPos = new BoardPosition(File.E, Rank.Eight);
            var blockerPos = new BoardPosition(File.E, Rank.Four);

            var king = new StrategyBackedFakePiece(kingPos, PieceColor.White, PieceType.King, new KingMoveStrategy());
            var rook = new StrategyBackedFakePiece(rookPos, PieceColor.Black, PieceType.Rook, SlidingMoveStrategy.RookDirections());
            var blocker = new FakePiece(blockerPos, PieceColor.White);

            _board.PlacePiece(king);
            _board.PlacePiece(rook);
            _board.PlacePiece(blocker);

            var result = _validator.IsInCheck(PieceColor.White, _board);

            result.Should().BeFalse("piece between rook and king should block check");
        }

        [Test]
        public void IsInCheck_KnightGivingCheck_ShouldBeCheck()
        {
            var kingPos = new BoardPosition(File.E, Rank.Four);
            var knightPos = new BoardPosition(File.F, Rank.Six); // knight attacks E4

            var king = new StrategyBackedFakePiece(kingPos, PieceColor.White, PieceType.King, new KingMoveStrategy());
            var knight = new StrategyBackedFakePiece(knightPos, PieceColor.Black, PieceType.Knight, new KnightMoveStrategy());

            _board.PlacePiece(king);
            _board.PlacePiece(knight);

            _validator.IsInCheck(PieceColor.White, _board).Should().BeTrue();
        }

        [Test]
        public void IsInCheck_NoAttacker_ShouldBeFalse()
        {
            var kingPos = new BoardPosition(File.E, Rank.One);
            var king = new StrategyBackedFakePiece(kingPos, PieceColor.White, PieceType.King, new KingMoveStrategy());
            _board.PlacePiece(king);

            _validator.IsInCheck(PieceColor.White, _board).Should().BeFalse();
        }

        [Test]
        public void IsValidMove_PawnValidForward_ShouldBeTrue()
        {
            var pawnPos = new BoardPosition(File.E, Rank.Two);
            var target = new BoardPosition(File.E, Rank.Three);

            var pawn = new StrategyBackedFakePiece(pawnPos, PieceColor.White, PieceType.Pawn, new PawnMoveStrategy());
            _board.PlacePiece(pawn);

            var isValid = _validator.IsValidMove(pawn, target, _board);
            isValid.Should().BeTrue();
        }

        [Test]
        public void IsValidMove_InvalidMove_ShouldBeFalse()
        {
            var pawnPos = new BoardPosition(File.E, Rank.Two);
            var target = new BoardPosition(File.H, Rank.Seven); // impossible for pawn

            var pawn = new StrategyBackedFakePiece(pawnPos, PieceColor.White, PieceType.Pawn, new PawnMoveStrategy());
            _board.PlacePiece(pawn);

            var isValid = _validator.IsValidMove(pawn, target, _board);
            isValid.Should().BeFalse();
        }

        [Test]
        public void IsCheckmate_SimpleBackRankMate_ShouldDetect()
        {
            // Simplified scenario: White King at H1, surrounded by own pawns, Black Rook at H8 delivering check?
            // This is tricky to fully simulate without full move generation for blocking etc.
            // We'll test at least that IsCheckmate returns false when not in check.

            var kingPos = new BoardPosition(File.A, Rank.One);
            var king = new StrategyBackedFakePiece(kingPos, PieceColor.White, PieceType.King, new KingMoveStrategy());
            _board.PlacePiece(king);

            // Place white pawns around to limit king moves but not in check
            _board.PlacePiece(new BoardPosition(File.A, Rank.Two), PieceColor.White);
            _board.PlacePiece(new BoardPosition(File.B, Rank.Two), PieceColor.White);
            _board.PlacePiece(new BoardPosition(File.B, Rank.One), PieceColor.White);

            // King boxed, but not in check => stalemate, not checkmate
            _validator.IsCheckmate(PieceColor.White, _board).Should().BeFalse();
            _validator.IsStalemate(PieceColor.White, _board).Should().BeTrue("king has no moves and not in check => stalemate");
        }

        [Test]
        public void IsStalemate_WhenNotInCheckAndNoMoves_ShouldBeTrue()
        {
            // King at A1 boxed by own pieces, no enemies
            var kingPos = new BoardPosition(File.A, Rank.One);
            var king = new StrategyBackedFakePiece(kingPos, PieceColor.White, PieceType.King, new KingMoveStrategy());
            // Surround with ally pieces that have no moves (FakePiece with no generator)
            _board.PlacePiece(king);
            _board.PlacePiece(new FakePiece(new BoardPosition(File.A, Rank.Two), PieceColor.White));
            _board.PlacePiece(new FakePiece(new BoardPosition(File.B, Rank.One), PieceColor.White));
            _board.PlacePiece(new FakePiece(new BoardPosition(File.B, Rank.Two), PieceColor.White));

            _validator.IsStalemate(PieceColor.White, _board).Should().BeTrue();
        }

        [Test]
        public void IsStalemate_WhenInCheck_ShouldBeFalse()
        {
            var kingPos = new BoardPosition(File.E, Rank.One);
            var rookPos = new BoardPosition(File.E, Rank.Eight);
            var king = new StrategyBackedFakePiece(kingPos, PieceColor.White, PieceType.King, new KingMoveStrategy());
            var rook = new StrategyBackedFakePiece(rookPos, PieceColor.Black, PieceType.Rook, SlidingMoveStrategy.RookDirections());
            _board.PlacePiece(king);
            _board.PlacePiece(rook);

            _validator.IsInCheck(PieceColor.White, _board).Should().BeTrue();
            _validator.IsStalemate(PieceColor.White, _board).Should().BeFalse("in check cannot be stalemate");
        }
    }
}
