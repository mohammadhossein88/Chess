using System;
using Chess.Board;
using Chess.Core.Enums;
using Chess.Core.Interfaces;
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
}
