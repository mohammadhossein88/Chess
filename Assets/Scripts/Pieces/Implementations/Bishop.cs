using Chess.Core.Interfaces;
using Chess.Pieces.Base;
using Chess.Pieces.MoveStrategies;

namespace Chess.Pieces.Implementations
{
    /// <summary>
    /// Bishop moves diagonally. Fixed bug where original added to local piecePositions instead of base list.
    /// Now delegates to sliding strategy.
    /// </summary>
    public class Bishop : Piece
    {
        protected override IMoveStrategy CreateMoveStrategy() => SlidingMoveStrategy.BishopDirections();
    }
}
