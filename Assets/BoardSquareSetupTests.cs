using System;
using System.Linq;
using System.Reflection;
using Chess.Board;
using Chess.Core.Enums;
using FluentAssertions;
using FluentAssertions.Execution;
using NUnit.Framework;
using UnityEngine;

public class BoardSquareSetupTests
{
    private GameObject _boardObject;
    private BoardSquareSetup _sut;
    private Rank[] _ranks;
    private Chess.Core.Enums.File[] _files;

    [SetUp]
    public void SetUp()
    {
        _ranks = Enum.GetValues(typeof(Rank)).Cast<Rank>().ToArray();
        _files = Enum.GetValues(typeof(Chess.Core.Enums.File))
                     .Cast<Chess.Core.Enums.File>()
                     .ToArray();

        _boardObject = new GameObject("Board");
        _sut = _boardObject.AddComponent<BoardSquareSetup>();

        int totalSquares = _ranks.Length * _files.Length;

        for (int i = 0; i < totalSquares; i++)
        {
            var child = new GameObject($"Square_{i}");
            child.transform.SetParent(_boardObject.transform);
            child.AddComponent<BoardSquare>();
        }

        InvokePrivateAwake(_sut);
    }

    [TearDown]
    public void TearDown()
    {
        if (_boardObject != null)
        {
            UnityEngine.Object.DestroyImmediate(_boardObject);
        }
    }

    [Test]
    public void Awake_Should_Get_All_Child_BoardSquares()//
    {
        int expectedCount = _ranks.Length * _files.Length;

        _sut.squares.Should().HaveCount(expectedCount);
    }

    [Test]
    public void Awake_Should_Assign_Rank_And_File_In_Enum_Order()
    {
        int index = 0;

        foreach (var rank in _ranks)
        {
            foreach (var file in _files)
            {
                var square = _sut.squares[index];

                using (new AssertionScope())
                {
                    square.rank.Should().Be(rank);
                    square.file.Should().Be(file);
                }

                index++;
            }
        }
    }

    [Test]
    public void Awake_Should_Split_Squares_Into_White_And_Black_Lists()
    {
        int expectedTotal = _ranks.Length * _files.Length;
        int expectedPerColor = expectedTotal / 2;

        using (new AssertionScope())
        {
            _sut.whiteSquare.Should().HaveCount(expectedPerColor);
            _sut.blackSquare.Should().HaveCount(expectedPerColor);

            _sut.whiteSquare.Should().OnlyContain(x => x.isWhiteSquare);
            _sut.blackSquare.Should().OnlyContain(x => !x.isWhiteSquare);
        }
    }

    [Test]
    public void Awake_Should_Alternate_Colors_Horizontally()
    {
        for (int rankIndex = 0; rankIndex < _ranks.Length; rankIndex++)
        {
            for (int fileIndex = 0; fileIndex < _files.Length - 1; fileIndex++)
            {
                int currentIndex = rankIndex * _files.Length + fileIndex;
                int nextIndex = currentIndex + 1;

                var current = _sut.squares[currentIndex];
                var next = _sut.squares[nextIndex];

                current.isWhiteSquare.Should().NotBe(
                    next.isWhiteSquare,
                    $"squares on the same rank should alternate color (rank {rankIndex}, file {fileIndex})");
            }
        }
    }

    [Test]
    public void Awake_Should_Alternate_Colors_Vertically()
    {
        for (int rankIndex = 0; rankIndex < _ranks.Length - 1; rankIndex++)
        {
            for (int fileIndex = 0; fileIndex < _files.Length; fileIndex++)
            {
                int currentIndex = rankIndex * _files.Length + fileIndex;
                int belowIndex = (rankIndex + 1) * _files.Length + fileIndex;

                var current = _sut.squares[currentIndex];
                var below = _sut.squares[belowIndex];

                current.isWhiteSquare.Should().NotBe(
                    below.isWhiteSquare,
                    $"squares on adjacent ranks should alternate color (rank {rankIndex}, file {fileIndex})");
            }
        }
    }

    private static void InvokePrivateAwake(BoardSquareSetup instance)
    {
        var awakeMethod = typeof(BoardSquareSetup).GetMethod(
            "Awake",
            BindingFlags.Instance | BindingFlags.NonPublic);

        awakeMethod.Should().NotBeNull("BoardSquareSetup must have a private Awake method");

        awakeMethod!.Invoke(instance, null);
    }
}