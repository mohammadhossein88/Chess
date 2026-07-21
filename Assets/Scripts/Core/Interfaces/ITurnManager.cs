using System;
using Chess.Core.Enums;

namespace Chess.Core.Interfaces
{
    /// <summary>
    /// Manages turn switching. SRP: Only turn state, not piece logic.
    /// </summary>
    public interface ITurnManager
    {
        PieceColor CurrentTurn { get; }
        event Action<PieceColor> OnTurnChanged;
        void SwitchTurn();
        bool IsMyTurn(PieceColor color);
    }

    public interface IInputService
    {
        event Action<IPiece> OnPieceSelected;
        event Action<IBoardSquare> OnSquareSelected;
        bool IsEnabled { get; set; }
    }

    public interface IPieceSelectionService
    {
        IPiece SelectedPiece { get; }
        void SelectPiece(IPiece piece);
        void ClearSelection();
        bool HasSelection { get; }
        event Action<IPiece> OnSelectionChanged;
    }

    public interface IGameStateService
    {
        bool IsGameOver { get; }
        PieceColor? Winner { get; }
        event Action<PieceColor> OnGameOver;
    }
}
