using System;
using Chess.Core.Enums;

namespace Chess.Core.ValueObjects
{
    /// <summary>
    /// Immutable Value Object representing a position on the chessboard.
    /// Replaces the original mutable PiecePosition class that had confusing x,y naming.
    /// 
    /// Responsibilities (SRP): Only holds and validates board coordinates.
    /// </summary>
    [Serializable]
    public readonly struct BoardPosition : IEquatable<BoardPosition>
    {
        public File File { get; }
        public Rank Rank { get; }

        public BoardPosition(File file, Rank rank)
        {
            File = file;
            Rank = rank;
        }

        public BoardPosition(int fileIndex, int rankIndex)
        {
            if (!IsValid(fileIndex, rankIndex))
                throw new ArgumentOutOfRangeException($"Invalid board indices: file={fileIndex}, rank={rankIndex}");
            
            File = (File)fileIndex;
            Rank = (Rank)rankIndex;
        }

        /// <summary>
        /// Attempts to offset this position by fileDelta and rankDelta.
        /// Returns false if resulting position would be off-board.
        /// </summary>
        public bool TryOffset(int fileDelta, int rankDelta, out BoardPosition result)
        {
            int newFile = (int)File + fileDelta;
            int newRank = (int)Rank + rankDelta;

            if (IsValid(newFile, newRank))
            {
                result = new BoardPosition(newFile, newRank);
                return true;
            }

            result = default;
            return false;
        }

        public static bool IsValid(int file, int rank) => file >= 0 && file < 8 && rank >= 0 && rank < 8;

        public bool Equals(BoardPosition other) => File == other.File && Rank == other.Rank;
        public override bool Equals(object obj) => obj is BoardPosition other && Equals(other);
        public override int GetHashCode() => HashCode.Combine((int)File, (int)Rank);

        public static bool operator ==(BoardPosition left, BoardPosition right) => left.Equals(right);
        public static bool operator !=(BoardPosition left, BoardPosition right) => !left.Equals(right);

        public override string ToString() => $"{File}{(int)Rank + 1}";

        // Compatibility helpers for legacy enums
        public int FileIndex => (int)File;
        public int RankIndex => (int)Rank;
    }
}
