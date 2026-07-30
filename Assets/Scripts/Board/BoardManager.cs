using System;
using System.Collections.Generic;
using System.Linq;
using Chess.Core.Enums;
using Chess.Core.Interfaces;
using Chess.Core.ValueObjects;
using Chess.Pieces.Base;
using UnityEngine;

namespace Chess.Board
{
    /// <summary>
    /// Central board state manager.
    /// Fixed naming: BoardMannger -> BoardManager, boardPeace -> boardRoot.
    /// SRP: Only manages board data and piece lookup. Does NOT handle input or turn logic.
    /// DIP: Implements IBoard, IPieceMover? Actually pieces depend on IBoard.
    /// </summary>
    public class BoardManager : MonoBehaviour, IBoard, IPieceMover
    {
        [Header("Board Setup")]
        [SerializeField] private GameObject whitePieceGameObject;
        [SerializeField] private GameObject blackPieceGameObject;
        [SerializeField] private Transform boardRoot; // Was boardPeace
        [HideInInspector] public List<BoardSquare> squares = new();
             private List<Piece> whitePieces = new();
            private List<Piece> blackPieces = new();
      
        

        // Fast lookup dictionaries
        private Dictionary<BoardPosition, BoardSquare> _squareByPos;
        private Dictionary<BoardPosition, IPiece> _pieceByPos;

        public IReadOnlyList<IBoardSquare> Squares => squares.Cast<IBoardSquare>().ToList();
        public event Action<Move> OnPieceMoved;

        private void Awake()
        {
            var white = whitePieceGameObject.transform.GetComponentsInChildren<Piece>();
            var black = blackPieceGameObject.transform.GetComponentsInChildren<Piece>();
            blackPieces = black.ToList();
            whitePieces = white.ToList();
            InitializeBoard();
        }

        /// <summary>
        /// Builds lookup maps from hierarchy if not manually assigned.
        /// Original code did this in Awake but with debug logs and fragile child iteration.
        /// </summary>
        private void InitializeBoard()
        {
            // Auto-collect squares from boardRoot if list empty
            if ((squares == null || squares.Count == 0) && boardRoot != null)
            {
                squares = new List<BoardSquare>();
                for (int i = 0; i < boardRoot.childCount; i++)
                {
                    var child = boardRoot.GetChild(i);
                    if (child.TryGetComponent<BoardSquare>(out var sq))
                        squares.Add(sq);
                }
            }

            _squareByPos = squares.ToDictionary(s => s.Position, s => s);
            _pieceByPos = new Dictionary<BoardPosition, IPiece>();

            // Register pieces
            foreach (var p in whitePieces.Concat(blackPieces))
            {
                if (p != null)
                    _pieceByPos[p.Position] = p;
            }
        }

        // IBoard implementation
        public IBoardSquare GetSquare(BoardPosition position)
        {
            _squareByPos.TryGetValue(position, out var sq);
            return sq;
        }

        public bool IsOccupied(BoardPosition position) => _pieceByPos.ContainsKey(position);

        public IPiece GetPieceAt(BoardPosition position)
        {
            _pieceByPos.TryGetValue(position, out var piece);
            return piece;
        }

        public bool IsOccupiedByAlly(BoardPosition pos, PieceColor color)
        {
            if (_pieceByPos.TryGetValue(pos, out var piece))
                return piece.Color == color;
            return false;
        }

        public bool IsOccupiedByEnemy(BoardPosition pos, PieceColor color)
        {
            if (_pieceByPos.TryGetValue(pos, out var piece))
                return piece.Color != color;
            return false;
        }

        /// <summary>
        /// IPieceMover: Try to move a piece.
        /// </summary>
        public bool TryMove(IPiece piece, BoardPosition target, IBoard boardContext)
        {
            if (piece == null) return false;
            if (!piece.CanMoveTo(target, this)) return false;

            var from = piece.Position;

            // Handle capture
            if (_pieceByPos.TryGetValue(target, out var captured))
            {
                // Remove captured piece from lists
                if (captured is Piece capturedMono)
                {
                    whitePieces.Remove(capturedMono);
                    blackPieces.Remove(capturedMono);
                    capturedMono.gameObject.SetActive(false); // Or destroy/pool
                }
                _pieceByPos.Remove(target);
            }

            // Update dictionaries
            _pieceByPos.Remove(from);
            _pieceByPos[target] = piece;

            // Update piece model
            piece.SetPosition(target);
            piece.MarkAsMoved();

            // Update view - find MonoBehaviour to move transform
            if (piece is Piece pieceMono)
            {
                var square = GetSquare(target) as BoardSquare;
                if (square != null)
                    pieceMono.transform.position = square.transform.position + Vector3.up * 0.1f; // small lift
            }

            OnPieceMoved?.Invoke(new Move(from, target, isCapture: captured != null));

            ClearHighlights();
            return true;
        }

        // Backward-compat overload
        public bool TryMove(IPiece piece, BoardPosition target) => TryMove(piece, target, this);

        /// <summary>
        /// Highlights possible moves for a piece.
        /// Original ActivePossibleMoves looped positions and called AcitveSqure(true) but never cleared.
        /// Now separated and auto-clears after move.
        /// </summary>
        public void ShowPossibleMoves(IPiece piece)
        {
            ClearHighlights();
            if (piece == null) return;

            var moves = piece.GetPossibleMoves(this);
            foreach (var pos in moves)
            {
                var sq = GetSquare(pos) as BoardSquare;
                sq?.SetHighlight(true);
            }
        }

        public void ClearHighlights()
        {
            foreach (var sq in squares)
                sq.SetHighlight(false);
        }

        // Original buggy method refactored for backward compatibility - now delegates cleanly
        [Obsolete("Use ShowPossibleMoves instead")]
        public void PlayerClickOnPiece(GameObject selectedPieceGameObject)
        {
            // Find IPiece from GameObject
            if (selectedPieceGameObject.TryGetComponent<IPiece>(out var piece))
            {
                ShowPossibleMoves(piece);
            }
        }

        // Helper for editor to register pieces after instantiation
        public void RegisterPiece(Piece piece)
        {
            if (piece.Color == PieceColor.White)
            {
                if (!whitePieces.Contains(piece)) whitePieces.Add(piece);
            }
            else
            {
                if (!blackPieces.Contains(piece)) blackPieces.Add(piece);
            }
            _pieceByPos[piece.Position] = piece;
        }

        // Compatibility properties to not break any other legacy code
        public List<Piece> WhitePieces => whitePieces;
        public List<Piece> BlackPieces => blackPieces;
        public List<BoardSquare> SquaresList => squares;
    }
}
