using System.Collections.Generic;
using Chess.Core.Enums;
using Chess.Core.ValueObjects;

namespace Chess.Core.Interfaces
{
    /// <summary>
    /// Abstraction for chess board state. DIP: pieces depend on this, not concrete BoardManager.
    /// ISP: Focused only on board queries, not rendering or input.
    /// </summary>
    public interface IBoard
    {
        /// <summary>All squares on board</summary>
        IReadOnlyList<IBoardSquare> Squares { get; }

        /// <summary>Get square at specific position, null if off-board</summary>
        IBoardSquare GetSquare(BoardPosition position);

        /// <summary>Is there any piece at position?</summary>
        bool IsOccupied(BoardPosition position);

        /// <summary>Get piece at position, null if empty</summary>
        IPiece GetPieceAt(BoardPosition position);

        /// <summary>Is position occupied by ally of given color?</summary>
        bool IsOccupiedByAlly(BoardPosition pos, PieceColor color);

        /// <summary>Is position occupied by enemy of given color?</summary>
        bool IsOccupiedByEnemy(BoardPosition pos, PieceColor color);
    }

    public interface IBoardSquare
    {
        BoardPosition Position { get; }
        bool IsWhiteSquare { get; }
        bool IsOccupied { get; }
    }
}
