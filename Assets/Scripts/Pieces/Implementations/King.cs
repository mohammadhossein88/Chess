using System;
using Chess.Core.Enums;
using Chess.Core.Interfaces;
using Chess.Pieces.Base;
using Chess.Pieces.MoveStrategies;

namespace Chess.Pieces.Implementations
{
    /// <summary>
    /// King moves one square any direction. Check logic in validator, not here (SRP).
    /// </summary>
    public class King : Piece
    {
        private void Start()
        {
            pieceType = PieceType.King;
            
        }

        protected override IMoveStrategy CreateMoveStrategy() => new KingMoveStrategy();
    }
}
