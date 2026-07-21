using Chess.Core.Interfaces;
using Chess.Pieces.Base;
using Chess.Pieces.MoveStrategies;

namespace Chess.Pieces.Implementations
{
    /// <summary>
    /// Rook moves orthogonally.
    /// </summary>
    public class Rook : Piece
    {
        protected override IMoveStrategy CreateMoveStrategy() => SlidingMoveStrategy.RookDirections();
    }
}
