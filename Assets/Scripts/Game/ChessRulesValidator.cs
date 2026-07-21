using System.Linq;
using Chess.Core.Enums;
using Chess.Core.Interfaces;
using Chess.Core.ValueObjects;

namespace Chess.Game.Rules
{
    /// <summary>
    /// Validates moves with check detection etc.
    /// SRP: Rule checking only.
    /// </summary>
    public class ChessRulesValidator : IMoveValidator
    {
        public bool IsValidMove(IPiece piece, BoardPosition target, IBoard board)
        {
            if (piece == null || board == null) return false;
            if (!piece.CanMoveTo(target, board)) return false;

            // Simple: prevent moving into check (would need full simulation)
            // For MVP we allow pseudo-legal moves, full check logic can be added without breaking OCP:
            // Create new validator that decorates this one.

            return true;
        }

        public bool IsInCheck(PieceColor kingColor, IBoard board)
        {
            // Find king
            var king = board.Squares
                .Select(s => board.GetPieceAt(s.Position))
                .FirstOrDefault(p => p != null && p.Type == PieceType.King && p.Color == kingColor);

            if (king == null) return false;

            // Check if any enemy piece attacks king Position
            foreach (var sq in board.Squares)
            {
                var attacker = board.GetPieceAt(sq.Position);
                if (attacker == null || attacker.Color == kingColor) continue;
                if (attacker.CanMoveTo(king.Position, board))
                    return true;
            }
            return false;
        }

        public bool IsCheckmate(PieceColor color, IBoard board)
        {
            if (!IsInCheck(color, board)) return false;

            // If king in check and no legal move exists for any piece of that color -> checkmate
            foreach (var sq in board.Squares)
            {
                var piece = board.GetPieceAt(sq.Position);
                if (piece == null || piece.Color != color) continue;
                var moves = piece.GetPossibleMoves(board);
                foreach (var move in moves)
                {
                    if (IsValidMove(piece, move, board))
                        return false; // Found escape move
                }
            }
            return true;
        }

        public bool IsStalemate(PieceColor color, IBoard board)
        {
            if (IsInCheck(color, board)) return false;

            foreach (var sq in board.Squares)
            {
                var piece = board.GetPieceAt(sq.Position);
                if (piece == null || piece.Color != color) continue;
                if (piece.GetPossibleMoves(board).Count > 0)
                    return false;
            }
            return true;
        }
    }
}
