using System;
using System.Collections.Generic;
using Chess.Core.Enums;
using Chess.Core.ValueObjects;
using FluentAssertions;
using NUnit.Framework;

namespace ChessCleaned.Tests.Core.ValueObjects
{
    /// <summary>
    /// Tests for BoardPosition value object.
    /// Covers validation, offset, equality, and ToString.
    /// </summary>
    [TestFixture]
    public class BoardPositionTests
    {
        [Test]
        public void Constructor_WithValidFileAndRank_ShouldSucceed()
        {
            // Arrange & Act
            var pos = new BoardPosition(File.E, Rank.Four);

            // Assert
            pos.File.Should().Be(File.E);
            pos.Rank.Should().Be(Rank.Four);
            pos.FileIndex.Should().Be(4);
            pos.RankIndex.Should().Be(3);
        }

        [Test]
        public void Constructor_WithValidIndices_ShouldSucceed()
        {
            var pos = new BoardPosition(0, 0); // A1
            pos.File.Should().Be(File.A);
            pos.Rank.Should().Be(Rank.One);
        }

        [TestCase(-1, 0)]
        [TestCase(0, -1)]
        [TestCase(8, 0)]
        [TestCase(0, 8)]
        [TestCase(10, 10)]
        public void Constructor_WithInvalidIndices_ShouldThrow(int file, int rank)
        {
            var act = new Func<BoardPosition>(() => new BoardPosition(file, rank));
            act.Should().Throw<ArgumentOutOfRangeException>();
        }

        [Test]
        public void IsValid_ShouldReturnTrueForInsideBoard()
        {
            BoardPosition.IsValid(0, 0).Should().BeTrue();
            BoardPosition.IsValid(7, 7).Should().BeTrue();
            BoardPosition.IsValid(3, 4).Should().BeTrue();
        }

        [Test]
        public void IsValid_ShouldReturnFalseForOutsideBoard()
        {
            BoardPosition.IsValid(-1, 0).Should().BeFalse();
            BoardPosition.IsValid(0, -1).Should().BeFalse();
            BoardPosition.IsValid(8, 8).Should().BeFalse();
            BoardPosition.IsValid(10, 5).Should().BeFalse();
        }

        [Test]
        public void TryOffset_ValidMove_ShouldReturnTrueAndNewPosition()
        {
            var start = new BoardPosition(File.D, Rank.Four); // D4 = (3,3)

            var success = start.TryOffset(1, 1, out var result);

            success.Should().BeTrue();
            result.Should().Be(new BoardPosition(File.E, Rank.Five));
        }

        [Test]
        public void TryOffset_OffBoard_ShouldReturnFalse()
        {
            var start = new BoardPosition(File.H, Rank.Eight); // H8

            var success = start.TryOffset(1, 1, out var result);

            success.Should().BeFalse();
            result.Should().Be(default(BoardPosition));
        }

        [Test]
        public void TryOffset_NegativeToA1_ShouldSucceed()
        {
            var start = new BoardPosition(File.B, Rank.Two);
            var success = start.TryOffset(-1, -1, out var result);
            success.Should().BeTrue();
            result.Should().Be(new BoardPosition(File.A, Rank.One));
        }

        [Test]
        public void Equality_SameCoordinates_ShouldBeEqual()
        {
            var pos1 = new BoardPosition(File.E, Rank.Four);
            var pos2 = new BoardPosition(File.E, Rank.Four);
            var pos3 = new BoardPosition(File.E, Rank.Five);

            (pos1 == pos2).Should().BeTrue();
            (pos1 != pos3).Should().BeTrue();
            pos1.Equals(pos2).Should().BeTrue();
            pos1.GetHashCode().Should().Be(pos2.GetHashCode());
        }

        [Test]
        public void ToString_ShouldReturnAlgebraicNotation()
        {
            var pos = new BoardPosition(File.E, Rank.Four);
            pos.ToString().Should().Be("E4"); // Because enum File=E (4) + Rank index+1 = 4
        }

        [Test]
        public void FileAndRank_ShouldCoverAll64Squares()
        {
            var positions = new HashSet<BoardPosition>();
            for (int f = 0; f < 8; f++)
            for (int r = 0; r < 8; r++)
            {
                positions.Add(new BoardPosition(f, r));
            }
            positions.Count.Should().Be(64);
        }
    }
}
