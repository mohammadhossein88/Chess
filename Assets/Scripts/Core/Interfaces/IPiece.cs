using System.Collections.Generic;
using Chess.Core.Enums;
using Chess.Core.ValueObjects;

namespace Chess.Core.Interfaces
{
    /// <summary>
    /// Contract for any chess piece. ISP segregated into small focused interfaces.
    /// LSP: Any IPiece can be substituted whether it's Pawn, Knight, etc.
    /// </summary>
    public interface IPiece
    {
        PieceType Type { get; }
        PieceColor Color { get; }
        BoardPosition Position { get; }
        
        /// <summary>Has this piece moved before? Relevant for pawn double move, castling.</summary>
        bool HasMoved { get; }

        /// <summary>
        /// Calculates all pseudo-legal moves (without check consideration).
        /// SRP: Piece knows HOW it moves, but board tells if blocked.
        /// </summary>
        IReadOnlyList<BoardPosition> GetPossibleMoves(IBoard board);

        /// <summary>Attempt to validate if a move is possible for this piece.</summary>
        bool CanMoveTo(BoardPosition target, IBoard board);

        /// <summary>Update internal position after successful move.</summary>
        void SetPosition(BoardPosition newPosition);

        void MarkAsMoved();
    }

    public interface IMoveStrategy
    {
        /// <summary>
        /// Strategy Pattern: Encapsulates varying move logic per piece type.
        /// OCP: Add new strategy without modifying piece classes.
        /// </summary>
        IEnumerable<BoardPosition> GenerateMoves(BoardPosition from, PieceColor color, IBoard board);
    }
}
