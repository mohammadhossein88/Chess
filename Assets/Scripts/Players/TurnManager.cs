using System;
using Chess.Core.Enums;
using Chess.Core.Interfaces;
using UnityEngine;

namespace Chess.Players
{
    /// <summary>
    /// Concrete Turn Manager.
    /// SRP: Only handles turn switching.
    /// Original PlayerFeature.ChangeStatePlayer was doing null check + state switch + calling PlayerChoosePieces() but never used.
    /// Now event-driven, easy to test (no MonoBehaviour dependency except for Unity event lifetime).
    /// Implements ITurnManager (DIP).
    /// </summary>
    public class TurnManager : MonoBehaviour, ITurnManager
    {
        [SerializeField] private PieceColor startingTurn = PieceColor.White;

        public PieceColor CurrentTurn { get; private set; }
        public event Action<PieceColor> OnTurnChanged;

        private void Awake()
        {
            CurrentTurn = startingTurn;
        }

        public void SwitchTurn()
        {
            CurrentTurn = CurrentTurn == PieceColor.White ? PieceColor.Black : PieceColor.White;
            Debug.Log($"[TurnManager] Turn switched to {CurrentTurn}");
            OnTurnChanged?.Invoke(CurrentTurn);
        }

        public bool IsMyTurn(PieceColor color) => color == CurrentTurn;

        // For testing / load game
        public void SetTurn(PieceColor color)
        {
            CurrentTurn = color;
            OnTurnChanged?.Invoke(CurrentTurn);
        }
    }
}
