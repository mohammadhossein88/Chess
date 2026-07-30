using System.Collections.Generic;
using Chess.Core.Enums;
using Chess.Core.Interfaces;
using Chess.Core.ValueObjects;
using NUnit.Framework;

namespace Chess.Pieces.MoveStrategies
{
    /// <summary>
    /// King one-square moves in all directions. Castling handled by higher-level validator.
    /// </summary>
    public class KingMoveStrategy : IMoveStrategy
    {
        private static readonly (int f, int r)[] Offsets =
        {
            (1,0), (-1,0), (0,1), (0,-1),
            (1,1), (1,-1), (-1,1), (-1,-1)
        };

        public IEnumerable<BoardPosition> GenerateMoves(BoardPosition from, PieceColor color, IBoard board)
        {
            foreach (var (fd, rd) in Offsets)
            {
                TestContext.WriteLine($"fd {fd} , rd {rd}");
                if (from.TryOffset(fd, rd, out var target))
                {
                    if (!board.IsOccupiedByAlly(target, color))
                        yield return target;
                }
            }
            // TODO: Add castling moves by checking HasMoved and rook positions via IBoard extended interface.
        }
    }
}
