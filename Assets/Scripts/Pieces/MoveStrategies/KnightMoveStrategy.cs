using System.Collections.Generic;
using Chess.Core.Enums;
using Chess.Core.Interfaces;
using Chess.Core.ValueObjects;

namespace Chess.Pieces.MoveStrategies
{
    /// <summary>
    /// Knight L-shaped jumps. Can jump over pieces.
    /// </summary>
    public class KnightMoveStrategy : IMoveStrategy
    {
        private static readonly (int f, int r)[] Offsets =
        {
            (1,2), (2,1), (2,-1), (1,-2),
            (-1,-2), (-2,-1), (-2,1), (-1,2)
        };

        public IEnumerable<BoardPosition> GenerateMoves(BoardPosition from, PieceColor color, IBoard board)
        {
            foreach (var (fd, rd) in Offsets)
            {
                if (from.TryOffset(fd, rd, out var target))
                {
                    if (!board.IsOccupiedByAlly(target, color))
                        yield return target;
                }
            }
        }
    }
}
