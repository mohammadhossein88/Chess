using Chess.Board;
using Chess.Core.Enums;
using Chess.Core.Interfaces;
using Chess.Game.Rules;
using UnityEngine;

namespace Chess.Game
{
    /// <summary>
    /// Main game orchestrator.
    /// Facade pattern: Simplifies interaction between subsystems (Board, Input, Players, Rules).
    /// SRP: Only orchestrates, not implement board logic itself.
    /// DIP: Depends on interfaces injected via Inspector or Find.
    /// 
    /// Flow:
    /// 1. BoardManager initializes board state
    /// 2. TurnManager starts with White
    /// 3. InputService waits for piece selection
    /// 4. SelectionManager highlights moves & calls BoardManager.TryMove
    /// 5. On move, TurnManager switches, Validator checks game over
    /// 
    /// Original code mixed all responsibilities in BoardMannger + PieceSelectionView + PlayerFeature.
    /// </summary>
    public class GameManager : MonoBehaviour, IGameStateService
    {
        [Header("Core Systems")] 
        [SerializeField] private BoardSquareSetup boardSquareSetup;
        [SerializeField] private BoardManager boardManager;
        [SerializeField] private Players.TurnManager turnManager;
        [SerializeField] private Players.PlayerManager playerManager;
        [SerializeField] private Input.SelectionManager selectionManager;

        private IMoveValidator _validator;

        public bool IsGameOver { get; private set; }
        public PieceColor? Winner { get; private set; }

        public event System.Action<PieceColor> OnGameOver;

        private void Awake()
        {
            // Dependency resolution (manual DI - could be replaced with Zenject)
            if (boardManager == null) boardManager = FindAnyObjectByType<BoardManager>();
            if (turnManager == null) turnManager = FindAnyObjectByType<Players.TurnManager>();
            if (playerManager == null) playerManager = FindAnyObjectByType<Players.PlayerManager>();
            if (selectionManager == null) selectionManager = FindAnyObjectByType<Input.SelectionManager>();
            boardManager.squares = boardSquareSetup.squares;
            _validator = new ChessRulesValidator();

            boardManager.OnPieceMoved += OnPieceMoved;
        }

        private void OnDestroy()
        {
            if (boardManager != null)
                boardManager.OnPieceMoved -= OnPieceMoved;
        }

        private void OnPieceMoved(Core.ValueObjects.Move move)
        {
            // After each move, check end conditions
            var currentTurnBeforeSwitch = turnManager.CurrentTurn == PieceColor.White ? PieceColor.Black : PieceColor.White;
            // Actually after switch, CurrentTurn is next player. Winner is opposite if checkmate.
            // So we need to check if next player is checkmated.

            var nextPlayerColor = turnManager.CurrentTurn;

            if (_validator.IsCheckmate(nextPlayerColor, boardManager))
            {
                IsGameOver = true;
                Winner = nextPlayerColor == PieceColor.White ? PieceColor.Black : PieceColor.White;
                Debug.Log($"[GameManager] Checkmate! Winner: {Winner}");
                OnGameOver?.Invoke(Winner.Value);
            }
            else if (_validator.IsStalemate(nextPlayerColor, boardManager))
            {
                IsGameOver = true;
                Winner = null;
                Debug.Log("[GameManager] Stalemate! Draw.");
            }
            else if (_validator.IsInCheck(nextPlayerColor, boardManager))
            {
                Debug.Log($"[GameManager] {nextPlayerColor} is in check!");
            }
        }

        // --- Legacy compatibility helpers for old scene setup ---

        [System.Obsolete("Use dependency injection via Inspector")]
        public BoardManager GetBoardManager() => boardManager;
    }
}
