using Chess.Core.Enums;
using Chess.Core.Interfaces;
using Chess.Pieces.Base;
using Chess.Pieces.MoveStrategies;

namespace Chess.Pieces.Implementations
{
    /// <summary>
    /// Pawn piece. Uses PawnMoveStrategy.
    /// </summary>
    public class Pawn : Piece
    {
        protected override IMoveStrategy CreateMoveStrategy() => new PawnMoveStrategy();
    }
}
