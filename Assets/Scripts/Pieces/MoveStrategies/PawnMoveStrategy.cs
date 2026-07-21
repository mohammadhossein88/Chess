using System.Collections.Generic;
using Chess.Core.Enums;
using Chess.Core.Interfaces;
using Chess.Core.ValueObjects;

namespace Chess.Pieces.MoveStrategies
{
    /// <summary>
    /// Pawn movement: forward 1, double on first move, diagonal captures.
    /// Direction depends on color: White moves toward Rank Eight (positive), Black toward One (negative).
    /// Fixes original bug where pawn moved on file instead of rank.
    /// </summary>
    public class PawnMoveStrategy : IMoveStrategy
    {
        public IEnumerable<BoardPosition> GenerateMoves(BoardPosition from, PieceColor color, IBoard board)
        {
            int forward = color == PieceColor.White ? 1 : -1;
            bool isWhite = color == PieceColor.White;

            // Forward 1
            if (from.TryOffset(0, forward, out var forwardOne) && !board.IsOccupied(forwardOne))
            {
                yield return forwardOne;

                // Forward 2 on first move
                bool isOnStartingRank = (isWhite && from.Rank == Rank.Two) || (!isWhite && from.Rank == Rank.Seven);
                if (isOnStartingRank && from.TryOffset(0, forward * 2, out var forwardTwo) && !board.IsOccupied(forwardTwo))
                {
                    yield return forwardTwo;
                }
            }

            // Diagonal captures
            foreach (int fileOffset in new[] { -1, 1 })
            {
                if (from.TryOffset(fileOffset, forward, out var diag))
                {
                    if (board.IsOccupiedByEnemy(diag, color))
                    {
                        yield return diag;
                    }
                    // En passant would be checked here via extended board state.
                }
            }
        }
    }
}
