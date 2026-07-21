using Chess.Core.Enums;

namespace Chess.Core.ValueObjects
{
    /// <summary>
    /// Represents a move intention from -> to.
    /// SRP: Data container only, no logic.
    /// </summary>
    public readonly struct Move
    {
        public BoardPosition From { get; }
        public BoardPosition To { get; }
        public PieceType? Promotion { get; }
        public bool IsCapture { get; }

        public Move(BoardPosition from, BoardPosition to, bool isCapture = false, PieceType? promotion = null)
        {
            From = from;
            To = to;
            IsCapture = isCapture;
            Promotion = promotion;
        }

        public override string ToString() => $"{From}->{To}" + (IsCapture ? " x" : "");
    }
}
