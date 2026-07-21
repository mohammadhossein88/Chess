using Chess.Core.Enums;
using Chess.Core.Interfaces;

namespace Chess.Players
{
    /// <summary>
    /// Player abstraction replacing old PlayerTakeTurn abstract class and empty WhitePlayer/BlackPlayer.
    /// SRP: Player only holds color and reference to turn manager.
    /// DIP: Depends on ITurnManager abstraction.
    /// LSP: Any IPlayer implementation (Human, AI) can be used.
    /// </summary>
    public interface IPlayer
    {
        PieceColor Color { get; }
        bool IsHuman { get; }
    }

    public abstract class PlayerBase : IPlayer
    {
        protected readonly ITurnManager TurnManager;

        protected PlayerBase(PieceColor color, ITurnManager turnManager)
        {
            Color = color;
            TurnManager = turnManager;
        }

        public PieceColor Color { get; }
        public abstract bool IsHuman { get; }

        public bool CanAct => TurnManager.IsMyTurn(Color);
    }

    /// <summary>
    /// Human player. Replaces WhitePlayer and BlackPlayer empty classes.
    /// OCP: To add AI, create AIPlayer : PlayerBase without modifying existing.
    /// </summary>
    public class HumanPlayer : PlayerBase
    {
        public HumanPlayer(PieceColor color, ITurnManager turnManager) : base(color, turnManager) { }
        public override bool IsHuman => true;
    }

    public class WhitePlayer : HumanPlayer
    {
        public WhitePlayer(ITurnManager turnManager) : base(PieceColor.White, turnManager) { }
    }

    public class BlackPlayer : HumanPlayer
    {
        public BlackPlayer(ITurnManager turnManager) : base(PieceColor.Black, turnManager) { }
    }

    // Example for future extension
    public class AIPlayer : PlayerBase
    {
        public AIPlayer(PieceColor color, ITurnManager turnManager) : base(color, turnManager) { }
        public override bool IsHuman => false;
    }
}
