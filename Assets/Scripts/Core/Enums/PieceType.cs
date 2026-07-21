namespace Chess.Core.Enums
{
    /// <summary>
    /// Defines all chess piece types.
    /// Follows Open/Closed: new piece variants can be added without modifying existing logic,
    /// thanks to strategy-based move generation.
    /// </summary>
    public enum PieceType
    {
        Pawn = 0,
        Knight = 1,
        Bishop = 2,
        Rook = 3,
        Queen = 4,
        King = 5
    }
}
