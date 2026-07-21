using Chess.Core.Interfaces;
using UnityEngine;

namespace Chess.Players
{
    /// <summary>
    /// Replaces original PlayerFeature MonoBehaviour.
    /// Original: held Dictionary, List> WhitePieces = new () with broken generic syntax (missing type args)
    /// and called ChangeStatePlayer with uninitialized field. Also MonoBehaviour with domain logic mixed.
    /// Now: Factory that creates players and delegates turn logic to TurnManager.
    /// </summary>
    public class PlayerManager : MonoBehaviour
    {
        [SerializeField] private TurnManager turnManager;

        private IPlayer _whitePlayer;
        private IPlayer _blackPlayer;

        public IPlayer WhitePlayer => _whitePlayer;
        public IPlayer BlackPlayer => _blackPlayer;
        public ITurnManager TurnManager => turnManager;

        private void Awake()
        {
            if (turnManager == null)
                turnManager = GetComponent<TurnManager>() ?? gameObject.AddComponent<TurnManager>();

            _whitePlayer = new WhitePlayer(turnManager);
            _blackPlayer = new BlackPlayer(turnManager);

            turnManager.OnTurnChanged += OnTurnChanged;
            Debug.Log($"[PlayerManager] Game started. Turn: {turnManager.CurrentTurn}");
        }

        private void OnTurnChanged(Core.Enums.PieceColor newTurn)
        {
            // Could trigger UI, AI, etc.
        }

        // Clean replacement for old ChangeStatePlayer
        public IPlayer GetCurrentPlayer()
        {
            return turnManager.CurrentTurn == Core.Enums.PieceColor.White ? _whitePlayer : _blackPlayer;
        }
    }
}
