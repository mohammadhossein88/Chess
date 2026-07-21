using Chess.Core.Interfaces;
using Chess.Pieces.Base;
using Chess.Pieces.MoveStrategies;

namespace Chess.Pieces.Implementations
{
    /// <summary>
    /// Knight piece - jumps in L shape.
    /// </summary>
    public class Knight : Piece
    {
        protected override IMoveStrategy CreateMoveStrategy() => new KnightMoveStrategy();
    }
}
