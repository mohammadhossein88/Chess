# File Mapping: Legacy -> Cleaned

| Legacy File (Dirty) | Cleaned Replacement | What Changed |
|---------------------|---------------------|--------------|
| `Board/BoardMannger.cs` | `Board/BoardManager.cs` | Typo fixed, SRP split, O(1) lookup via Dictionary, no direct dependency on PieceSelectionView, implements IBoard & IPieceMover, highlight clear logic added, TryMove validates |
| `Board/BoardSquares.cs` | `Board/BoardSquare.cs` | Plural->Singular, AcitveSqure->SetHighlight, removed empty Start/Update, added Initialize method, IsOccupied tracking, OnValidate auto color |
| `Player/PlayerFeature.cs` | `Players/PlayerManager.cs` | Fixed invalid `Dictionary, List>` syntax, removed MonoBehaviour God object, uses TurnManager, Factory for players |
| `Player/PlayerTakeTurn.cs` | `Players/Player.cs` + `Core/Interfaces/ITurnManager.cs` | Replaced abstract with interface ISP split, now PlayerBase is pure domain object not MonoBehaviour, CanAct via TurnManager |
| `Player/WhitePlayer.cs` | `Players/Player.cs` (WhitePlayer class inside) | Was empty override, now inherits HumanPlayer with color White, constructor injection |
| `Player/BlackPlayer.cs` | `Players/Player.cs` (BlackPlayer class inside) | Same |
| `piece/Pieces.cs` | `Pieces/Base/Piece.cs` + `Core/Enums/*` + `Core/ValueObjects/BoardPosition.cs` | Split enums to own files, Horizontal/Vertical renamed File/Rank, PiecePosition mutable class -> immutable BoardPosition struct with TryOffset validation, PosibaleMove typo fixed, removed dead ChangePiesPosition, now uses IMoveStrategy composition |
| `piece/Pawn.cs` | `Pieces/Implementations/Pawn.cs` + `Pieces/MoveStrategies/PawnMoveStrategy.cs` | Fixed direction bug (was moving on file not rank), adds forward blocking check, double move from start rank, diagonal capture only if enemy, no longer accumulates duplicates |
| `piece/Knight.cs` | `Pieces/Implementations/Knight.cs` + `KnightMoveStrategy.cs` | Fixed bug: was adding to local piecePositions instead of base list, now uses strategy |
| `piece/Bishop.cs` | `Pieces/Implementations/Bishop.cs` + `SlidingMoveStrategy.cs` | Same bug fix, now uses BishopDirections sliding strategy with blocking logic |
| `piece/Rook.cs` | `Pieces/Implementations/Rook.cs` + `SlidingMoveStrategy.cs` | Same |
| `piece/Queen.cs` | `Pieces/Implementations/Queen.cs` + `SlidingMoveStrategy.cs` | Same, queen now queen directions |
| `piece/King.cs` | `Pieces/Implementations/King.cs` + `KingMoveStrategy.cs` | Same |
| `piece/PieceSelectionView.cs` | `Input/InputService.cs` (RaycastInputService + SelectionManager) | Removed magic layers, removed double GetMouseButtonDown race, removed _piece null bug, split SRP into input emitter and selection manager, uses LayerMask via Inspector, event-driven, turn check via TurnManager not local bool isWhiteTurn, uses IBoard not concrete BoardMannger, validates move before teleport |

New files with no legacy equivalent (added for SOLID):

- `Core/Interfaces/IBoard.cs` - abstraction DIP
- `Core/Interfaces/IPiece.cs` - includes IMoveStrategy contract
- `Core/Interfaces/ITurnManager.cs` - IInputService, IPieceSelectionService, IGameStateService
- `Core/Interfaces/IMoveValidator.cs` - validation abstraction
- `Core/ValueObjects/Move.cs` - immutable move record
- `Game/ChessRulesValidator.cs` - check/checkmate logic extracted
- `Game/GameManager.cs` - Facade orchestrator
- `Presentation/PieceView.cs` & `SquareHighlighter.cs` - view separation

