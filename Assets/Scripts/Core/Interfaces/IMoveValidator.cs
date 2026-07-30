using Chess.Core.Enums;
using Chess.Core.ValueObjects;
using Chess.Core.Interfaces;

namespace Chess.Core.Interfaces
{
    /// <summary>
    /// Validates moves against chess rules (check, pin, etc.).
    /// DIP: High level GameManager depends on abstraction, not concrete rule check.
    /// </summary>
    public interface IMoveValidator
    {
        bool IsValidMove(IPiece piece, BoardPosition target, IBoard board);
        bool IsInCheck(PieceColor kingColor, IBoard board);
        bool IsCheckmate(PieceColor color, IBoard board);
        bool IsStalemate(PieceColor color, IBoard board);
    }

    public interface IPieceMover
    {
        /// <summary>
        /// Executes a move if valid. Returns true on success.
        /// Command pattern.
        /// </summary>
        bool TryMove(IPiece piece, BoardPosition target, IBoard board);
        event System.Action<Move> OnPieceMoved;
    }
}
