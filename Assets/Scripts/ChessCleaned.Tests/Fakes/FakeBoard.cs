using System;
using System.Collections.Generic;
using System.Linq;
using Chess.Core.Enums;
using Chess.Core.Interfaces;
using Chess.Core.ValueObjects;

namespace ChessCleaned.Tests.Fakes
{
    /// <summary>
    /// In-memory fake board for unit testing move strategies.
    /// No Unity dependency, implements IBoard.
    /// </summary>
    public class FakeBoard : IBoard
    {
        private readonly Dictionary<BoardPosition, IPiece> _pieces = new();
        private readonly List<IBoardSquare> _squares;

        public FakeBoard()
        {
            // Build all 64 squares as fake squares
            var squares = new List<IBoardSquare>();
            for (int f = 0; f < 8; f++)
            for (int r = 0; r < 8; r++)
            {
                var pos = new BoardPosition(f, r);
                squares.Add(new FakeSquare(pos));
            }
            _squares = squares;
        }

        public IReadOnlyList<IBoardSquare> Squares => _squares;

        public IBoardSquare GetSquare(BoardPosition position)
        {
            return _squares.FirstOrDefault(s => s.Position == position);
        }

        public bool IsOccupied(BoardPosition position) => _pieces.ContainsKey(position);

        public IPiece GetPieceAt(BoardPosition position)
        {
            _pieces.TryGetValue(position, out var piece);
            return piece;
        }

        public bool IsOccupiedByAlly(BoardPosition pos, PieceColor color)
        {
            if (_pieces.TryGetValue(pos, out var p))
                return p.Color == color;
            return false;
        }

        public bool IsOccupiedByEnemy(BoardPosition pos, PieceColor color)
        {
            if (_pieces.TryGetValue(pos, out var p))
                return p.Color != color;
            return false;
        }

        // Test helpers
        public void PlacePiece(IPiece piece)
        {
            _pieces[piece.Position] = piece;
        }

        public void PlacePiece(BoardPosition pos, PieceColor color, PieceType type = PieceType.Pawn)
        {
            _pieces[pos] = new FakePiece(pos, color, type);
        }

        public void RemovePiece(BoardPosition pos) => _pieces.Remove(pos);
        public void Clear() => _pieces.Clear();
    }

    public class FakeSquare : IBoardSquare
    {
        public FakeSquare(BoardPosition position)
        {
            Position = position;
            IsWhiteSquare = ((int)position.File + (int)position.Rank) % 2 == 0;
        }
        public BoardPosition Position { get; }
        public bool IsWhiteSquare { get; }
        public bool IsOccupied => false; // Determined by board's piece map, not here
    }

    public class FakePiece : IPiece
    {
        public FakePiece(BoardPosition pos, PieceColor color, PieceType type = PieceType.Pawn, bool hasMoved = false)
        {
            Position = pos;
            Color = color;
            Type = type;
            HasMoved = hasMoved;
        }

        public PieceType Type { get; }
        public PieceColor Color { get; }
        public BoardPosition Position { get; private set; }
        public bool HasMoved { get; private set; }

        private Func<IBoard, IReadOnlyList<BoardPosition>> _moveGenerator;

        public void SetMoveGenerator(Func<IBoard, IReadOnlyList<BoardPosition>> gen) => _moveGenerator = gen;

        public IReadOnlyList<BoardPosition> GetPossibleMoves(IBoard board)
        {
            if (_moveGenerator != null)
                return _moveGenerator(board);

            // Default: no moves, used for blocking pieces
            return Array.Empty<BoardPosition>();
        }

        public bool CanMoveTo(BoardPosition target, IBoard board)
        {
            return GetPossibleMoves(board).Contains(target);
        }

        public void SetPosition(BoardPosition newPosition) => Position = newPosition;
        public void MarkAsMoved() => HasMoved = true;
    }

    /// <summary>
    /// Fake piece that delegates move generation to a real IMoveStrategy.
    /// Use for testing validator etc.
    /// </summary>
    public class StrategyBackedFakePiece : IPiece
    {
        private readonly IMoveStrategy _strategy;
        public StrategyBackedFakePiece(BoardPosition pos, PieceColor color, PieceType type, IMoveStrategy strategy)
        {
            Position = pos;
            Color = color;
            Type = type;
            _strategy = strategy;
        }
        public PieceType Type { get; }
        public PieceColor Color { get; }
        public BoardPosition Position { get; private set; }
        public bool HasMoved { get; private set; }

        public IReadOnlyList<BoardPosition> GetPossibleMoves(IBoard board)
        {
            return _strategy.GenerateMoves(Position, Color, board).ToList();
        }

        public bool CanMoveTo(BoardPosition target, IBoard board) => GetPossibleMoves(board).Contains(target);
        public void SetPosition(BoardPosition newPosition) => Position = newPosition;
        public void MarkAsMoved() => HasMoved = true;
    }
}
