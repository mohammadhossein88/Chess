using System;
using Chess.Board;
using Chess.Core.Interfaces;
using Chess.Core.ValueObjects;
using UnityEngine;

namespace Chess.Input
{
    /// <summary>
    /// Manages current selection state.
    /// </summary>
    public class SelectionManager : MonoBehaviour, IPieceSelectionService
    {
        [SerializeField] private BoardManager boardManager;
        [SerializeField] private Players.TurnManager turnManager;

        public IPiece SelectedPiece { get; private set; }
        public bool HasSelection => SelectedPiece != null;
        public event Action<IPiece> OnSelectionChanged;

        private IInputService _inputService;

        private void Awake()
        {
            _inputService = GetComponent<IInputService>() ?? GetComponent<RaycastInputService>();
            if (_inputService == null)
                Debug.LogWarning("[SelectionManager] No IInputService found on same GameObject.");

            if (boardManager == null)
                boardManager = FindAnyObjectByType<BoardManager>();
            if (turnManager == null)
                turnManager = FindAnyObjectByType<Players.TurnManager>();
        }

        private void OnEnable()
        {
            if (_inputService != null)
            {
                _inputService.OnPieceSelected += HandlePieceSelected;
                _inputService.OnSquareSelected += HandleSquareSelected;
            }
        }

        private void OnDisable()
        {
            if (_inputService != null)
            {
                _inputService.OnPieceSelected -= HandlePieceSelected;
                _inputService.OnSquareSelected -= HandleSquareSelected;
            }
        }

        private void HandlePieceSelected(IPiece piece)
        {
            if (turnManager != null && !turnManager.IsMyTurn(piece.Color))
            {
                // If enemy piece clicked and we have a selection, treat as capture attempt
                if (HasSelection && piece.Color != SelectedPiece.Color)
                {
                    AttemptMove(piece.Position);
                    return;
                }

                Debug.Log($"[Selection] Not {piece.Color}'s turn!");
                return;
            }

            // Same piece clicked again => deselect
            if (SelectedPiece == piece)
            {
                ClearSelection();
                return;
            }

            SelectPiece(piece);
        }

        private void HandleSquareSelected(IBoardSquare square)
        {
            if (!HasSelection)
                return;

            AttemptMove(square.Position);
        }

        private void AttemptMove(BoardPosition target)
        {
            if (SelectedPiece == null) return;

            bool success = boardManager.TryMove(SelectedPiece, target);
            if (success)
            {
                turnManager?.SwitchTurn();
                ClearSelection();
            }
            else
            {
                Debug.Log($"[Selection] Invalid move {SelectedPiece.Position} -> {target}");
                // Keep selection for retry, or clear? We keep.
            }
        }

        public void SelectPiece(IPiece piece)
        {
            SelectedPiece = piece;
            boardManager?.ShowPossibleMoves(piece);
            OnSelectionChanged?.Invoke(piece);
        }

        public void ClearSelection()
        {
            SelectedPiece = null;
            boardManager?.ClearHighlights();
            OnSelectionChanged?.Invoke(null);
        }
    }
}