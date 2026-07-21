using Chess.Core.Interfaces;
using Chess.Pieces.Base;
using Chess.Pieces.MoveStrategies;

namespace Chess.Pieces.Implementations
{
    /// <summary>
    /// Queen combines rook + bishop.
    /// </summary>
    public class Queen : Piece
    {
        protected override IMoveStrategy CreateMoveStrategy() => SlidingMoveStrategy.QueenDirections();
    }
}
