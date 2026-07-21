using System.Collections.Generic;
using System.Linq;
using Chess.Core.Enums;
using Chess.Core.Interfaces;
using Chess.Core.ValueObjects;
using UnityEngine;

namespace Chess.Pieces.Base
{
    /// <summary>
    /// Abstract base for all chess pieces. Implements IPiece.
    /// SRP: Handles generic piece lifecycle, delegates move generation to strategy (Composition over Inheritance).
    /// DIP: Depends on IMoveStrategy and IBoard abstractions.
    /// LSP: Subclasses can replace base without breaking client code.
    /// 
    /// Original code: Pieces (typo) had PosibaleMove list + abstract PossibleMove() that subclasses incorrectly populated piecePositions
    /// instead of PosibaleMove, causing empty moves. Also had dead code ChangePiesPosition with tag comparison loop.
    /// This refactor fixes all of that.
    /// </summary>
    public abstract class Piece : MonoBehaviour, IPiece
    {
        [Header("Piece Data")]
        [SerializeField] protected PieceType pieceType;
        [SerializeField] protected PieceColor pieceColor;
        [SerializeField] protected BoardPosition currentPosition; // Serialized for inspector debug

        protected IMoveStrategy moveStrategy;
        public bool HasMoved { get; private set; }

        // IPiece properties
        public PieceType Type => pieceType;
        public PieceColor Color => pieceColor;
        public BoardPosition Position => currentPosition;

        /// <summary>
        /// Child classes must inject their move strategy.
        /// Template Method pattern.
        /// </summary>
        protected abstract IMoveStrategy CreateMoveStrategy();

        protected virtual void Awake()
        {
            moveStrategy = CreateMoveStrategy();
            HasMoved = false;
        }

        /// <summary>
        /// Gets all valid destination squares from current position given board state.
        /// </summary>
        public IReadOnlyList<BoardPosition> GetPossibleMoves(IBoard board)
        {
            if (moveStrategy == null)
                moveStrategy = CreateMoveStrategy();

            return moveStrategy.GenerateMoves(currentPosition, pieceColor, board).ToList();
        }

        public bool CanMoveTo(BoardPosition target, IBoard board)
        {
            return GetPossibleMoves(board).Contains(target);
        }

        public void SetPosition(BoardPosition newPosition)
        {
            currentPosition = newPosition;
            // Sync transform to board square world position is handled by PieceView (SRP separation).
        }

        public void MarkAsMoved() => HasMoved = true;

        // --- Unity-specific helpers (View separation recommended) ---
        /// <summary>
        /// Called by BoardManager when placing piece via editor setup.
        /// </summary>
        public void Initialize(PieceType type, PieceColor color, BoardPosition position)
        {
            pieceType = type;
            pieceColor = color;
            currentPosition = position;
            HasMoved = false;
            moveStrategy = CreateMoveStrategy();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            // Keep inspector consistent
            if (moveStrategy == null)
                moveStrategy = CreateMoveStrategy();
        }
#endif
    }
}
