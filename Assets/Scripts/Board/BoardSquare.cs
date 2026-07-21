using Chess.Core.Enums;
using Chess.Core.Interfaces;
using Chess.Core.ValueObjects;
using UnityEngine;

namespace Chess.Board
{
    /// <summary>
    /// Represents a single square on the board.
    /// Renamed from BoardSquares (plural) and fixed typo AcitveSqure -> SetHighlight.
    /// SRP: Only holds square data and visual highlight state.
    /// </summary>
    public class BoardSquare : MonoBehaviour, IBoardSquare
    {
        [Header("Square Data")]
        [SerializeField] private File file;
        [SerializeField] private Rank rank;
        [SerializeField] private bool isWhiteSquare;

        [Header("Visuals")]
        [SerializeField] private GameObject highlightObject; // Child indicator for possible move

        public BoardPosition Position => new BoardPosition(file, rank);
        public bool IsWhiteSquare => isWhiteSquare;
        public bool IsOccupied { get; private set; }

        // For compatibility with original typo-s code: expose underlying enums
        public File File => file;
        public Rank RankProperty => rank;

        private void Awake()
        {
            if (highlightObject == null && transform.childCount > 0)
                highlightObject = transform.GetChild(0).gameObject;
            
            SetHighlight(false);
        }

        /// <summary>
        /// Highlights this square as a possible move destination.
        /// Original: AcitveSqure(bool isAcitve) with typo and direct child activation.
        /// </summary>
        public void SetHighlight(bool isActive)
        {
            if (highlightObject != null)
                highlightObject.SetActive(isActive);
        }

        // Backward compatibility wrapper - marked obsolete
        [System.Obsolete("Use SetHighlight instead - typo fixed")]
        public void AcitveSqure(bool isActive) => SetHighlight(isActive);

        public void SetOccupied(bool occupied) => IsOccupied = occupied;

        // Allow board factory to init from code
        public void Initialize(File f, Rank r, bool isWhite)
        {
            file = f;
            rank = r;
            isWhiteSquare = isWhite;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            // Auto-calc color based on position for less manual work
            isWhiteSquare = ((int)file + (int)rank) % 2 == 0;
        }
#endif
    }
}
