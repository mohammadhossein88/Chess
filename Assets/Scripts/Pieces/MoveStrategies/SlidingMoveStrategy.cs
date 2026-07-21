using System.Collections.Generic;
using Chess.Core.Enums;
using Chess.Core.Interfaces;
using Chess.Core.ValueObjects;

namespace Chess.Pieces.MoveStrategies
{
    /// <summary>
    /// Sliding strategy for Bishop, Rook, Queen.
    /// SRP: Only handles ray-casting logic.
    /// OCP: Reusable by multiple pieces with different direction sets.
    /// </summary>
    public class SlidingMoveStrategy : IMoveStrategy
    {
        private readonly (int fileDelta, int rankDelta)[] _directions;

        /// <param name="directions">Unit vectors for sliding, e.g. (1,1) for diagonal.</param>
        public SlidingMoveStrategy(params (int, int)[] directions)
        {
            _directions = directions;
        }

        public IEnumerable<BoardPosition> GenerateMoves(BoardPosition from, PieceColor color, IBoard board)
        {
            foreach (var (fDelta, rDelta) in _directions)
            {
                var current = from;
                while (current.TryOffset(fDelta, rDelta, out var next))
                {
                    current = next;

                    if (board.IsOccupiedByAlly(current, color))
                        break; // Blocked by ally

                    yield return current;

                    if (board.IsOccupiedByEnemy(current, color))
                        break; // Can capture enemy, but stop after
                }
            }
        }

        // Factory helpers for common pieces
        public static SlidingMoveStrategy RookDirections() =>
            new SlidingMoveStrategy((1,0), (-1,0), (0,1), (0,-1));

        public static SlidingMoveStrategy BishopDirections() =>
            new SlidingMoveStrategy((1,1), (1,-1), (-1,1), (-1,-1));

        public static SlidingMoveStrategy QueenDirections() =>
            new SlidingMoveStrategy(
                (1,0), (-1,0), (0,1), (0,-1),
                (1,1), (1,-1), (-1,1), (-1,-1)
            );
    }
}
