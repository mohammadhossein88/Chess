using System;
using Chess.Board;
using Chess.Core.Enums;
using Chess.Core.Interfaces;
using Chess.Core.ValueObjects;
using UnityEngine;

namespace Chess.Input
{
    /// <summary>
    /// Clean input handling replacing original PieceSelectionView.
    /// Original bugs:
    /// - Magic layer numbers 3,6,7 hardcoded
    /// - Two Input.GetMouseButtonDown(0) checks in same Update that conflicted
    /// - _piece never assigned, GetSelectedPiece() returning null
    /// - Mixed camera, raycast, board logic, turn logic in one class
    /// - Raycast without layerMask for 100 distance then again without...
    /// 
    /// New: SRP separation:
    /// - InputService only emits events
    /// - SelectionManager decides what to do
    /// - BoardManager only handles board state
    /// DIP: Depends on interfaces and injected references.
    /// </summary>
    public class RaycastInputService : MonoBehaviour, IInputService
    {
        [Header("References")]
        [SerializeField] private Camera mainCamera;
        [SerializeField] private LayerMask pieceLayerMask; // White + Black piece layers
        [SerializeField] private LayerMask squareLayerMask; // Board squares layer
        [SerializeField] private float rayDistance = 100f;

        public event Action<IPiece> OnPieceSelected;
        public event Action<IBoardSquare> OnSquareSelected;

        public bool IsEnabled { get; set; } = true;

        private void Awake()
        {
            if (mainCamera == null)
                mainCamera = Camera.main;
        }

        private void Update()
        {
            if (!IsEnabled) return;
            if (!UnityEngine.Input.GetMouseButtonDown(0)) return;

            var mousePos = UnityEngine.Input.mousePosition;
            var ray = mainCamera.ScreenPointToRay(mousePos);

            // First try piece
            if (Physics.Raycast(ray, out var pieceHit, rayDistance, pieceLayerMask))
            {
                if (pieceHit.collider.TryGetComponent<IPiece>(out var piece))
                {
                    Debug.Log($"[Input] Piece selected: {piece.Color} {piece.Type} at {piece.Position}");
                    OnPieceSelected?.Invoke(piece);
                    return; // Don't also select square under piece
                }
            }

            // Then try square
            if (Physics.Raycast(ray, out var squareHit, rayDistance, squareLayerMask))
            {
                if (squareHit.collider.TryGetComponent<BoardSquare>(out var square))
                {
                    Debug.Log($"[Input] Square selected: {square.Position}");
                    OnSquareSelected?.Invoke(square);
                }
            }
        }
    }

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
