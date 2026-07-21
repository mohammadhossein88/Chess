# SOLID Principles Applied to Chess Refactor

## 1. Single Responsibility Principle (SRP)

> A class should have one reason to change.

### Before (Violations)

- `BoardMannger`: 
  - Scanning hierarchy for squares
  - Holding white/black pieces
  - Finding square by position
  - Highlighting possible moves
  - Moving piece transform
  - Debug logging

- `PieceSelectionView`:
  - Camera raycasting
  - Layer mask handling
  - Turn check (`isWhiteTurn`)
  - Selection state (`_isPlayerSelectAPices`)
  - Calling board manager
  - Storing new position transform

- `Pieces`:
  - Unity lifecycle (MonoBehaviour)
  - Position storage
  - Move list storage
  - Move validation (`Move()`)
  - Strange tag comparison logic (`ChangePiesPosition`)

### After (Fix)

| Class | Single Responsibility |
|-------|------------------------|
| `BoardManager` | Board state query & mutation only. No input. |
| `BoardSquare` | Single square data + highlight toggle |
| `RaycastInputService` | Convert mouse click to world ray, emit events |
| `SelectionManager` | Track selected piece, decide select/deselect/move intent |
| `TurnManager` | Turn enum + Switch + event |
| `Piece` | Model: type, color, position, HasMoved + delegate to strategy |
| `SlidingMoveStrategy` | Generate sliding moves, nothing else |
| `GameManager` | Orchestrate & check game over |
| `ChessRulesValidator` | Rule checking only |
| `PieceView` | Visual feedback only |

**Result**: Change input method (e.g., touch instead of mouse) -> only modify `RaycastInputService`. Change win condition -> only `ChessRulesValidator`. Change how queen moves -> only `SlidingMoveStrategy`.

## 2. Open/Closed Principle (OCP)

> Open for extension, closed for modification.

### Before

To add new piece, you'd have to:
- Modify `BoardMannger.PlayerClickOnPiece` if special logic
- Modify `Pieces` base if need new list
No way to reuse move logic. Bishop, Rook, Queen duplicated for-loop code.

### After

- `IMoveStrategy` is open for extension: add new class implementing `GenerateMoves` without touching existing pieces or board.
- `Piece` is open: create new subclass, override `CreateMoveStrategy()` returning your new strategy.
- `TurnManager` event-driven: add new listener (UI, AI, sound) without modifying TurnManager.

**Example extension**:

```csharp
public class AmazonMoveStrategy : IMoveStrategy {
    private readonly IMoveStrategy queen = SlidingMoveStrategy.QueenDirections();
    private readonly IMoveStrategy knight = new KnightMoveStrategy();
    public IEnumerable<BoardPosition> GenerateMoves(...) => queen.GenerateMoves(...).Concat(knight.GenerateMoves(...));
}
public class Amazon : Piece {
    protected override IMoveStrategy CreateMoveStrategy() => new AmazonMoveStrategy();
}
```

Zero changes to `BoardManager` or `GameManager`.

## 3. Liskov Substitution Principle (LSP)

> Subtypes must be substitutable for base types without breaking.

### Before Violation

Base class `Pieces` had `protected List<PiecePosition> PosibaleMove` and `GetPossibleMove() => PosibaleMove`.
Subclasses `Bishop`, `King`, `Knight`, `Rook`, `Queen` created **own** `public List<PiecePosition> piecePositions` and added moves there, leaving `PosibaleMove` empty.

```csharp
// Client code expecting base contract:
Pieces p = new Bishop();
p.PossibleMove();
var moves = p.GetPossibleMove(); // Expected: bishop moves, Actual: empty list! Violates LSP
```

Also `PlayerTakeTurn` abstract with `PlayerChoosePieces()`, `PlayerMoveThePieces()`, `PlayerChangeTurn()` all empty in `WhitePlayer`/`BlackPlayer` -> no behavior, but contract implied behavior.

### After Fix

- All `Piece` subclasses use **same** path: `CreateMoveStrategy()` injected, base `GetPossibleMoves()` calls strategy. No subclass can break by forgetting to populate correct list.
- `IPiece` interface guarantee: any IPiece returns valid moves for its Position + board. Tested via same `CanMoveTo` path.
- `PlayerBase`: `WhitePlayer` and `BlackPlayer` correctly report `Color` and delegate turn check to `TurnManager`. `AIPlayer` can substitute `HumanPlayer` because both implement `IPlayer` with `IsHuman` flag, and game loop only depends on `CanAct` (turn check).

## 4. Interface Segregation Principle (ISP)

> Don't force clients to depend on methods they don't use.

### Before

- `PlayerTakeTurn` forced 3 methods. `WhitePlayer` and `BlackPlayer` left them empty - they were forced to implement unused operations.
- `BoardMannger` was one huge class with all operations; input system needed only `ShowPossibleMoves` but got access to whole board piece lists mutably.

### After

Split into small focused interfaces:

- `IBoard`: `GetSquare`, `IsOccupied`, `GetPieceAt`, `IsOccupiedByAlly/Enemy` -> used by MoveStrategies.
- `IBoardSquare`: `Position`, `IsWhiteSquare`, `IsOccupied` -> used by UI.
- `IPieceMover`: `TryMove` -> used only by `SelectionManager`.
- `ITurnManager`: `CurrentTurn`, `SwitchTurn`, `IsMyTurn`, event -> used by Player and Selection.
- `IInputService`: `OnPieceSelected`, `OnSquareSelected` -> used by SelectionManager only.
- `IPieceSelectionService`: `SelectedPiece`, `SelectPiece`, `ClearSelection` -> used by PieceView/UI.
- `IMoveStrategy`: Single method `GenerateMoves` -> used by Piece only.
- `IMoveValidator`: `IsValidMove`, `IsInCheck`, etc. -> used by GameManager only.

Client `KnightMoveStrategy` depends only on `IBoard`, not on whole `BoardManager`. Client `RaycastInputService` does not need to know about turn.

## 5. Dependency Inversion Principle (DIP)

> High-level modules should not depend on low-level modules; both should depend on abstractions. Abstractions should not depend on details.

### Before

- `BoardMannger` depended directly on concrete `PieceSelectionView` field: `public PieceSelectionView pieceSelectionView;`
- `PieceSelectionView` depended directly on concrete `BoardMannger`: `public BoardMannger BoardMannger;`
- Circular dependency! Also both depend on concrete Unity types, hard to mock.
- `PlayerFeature` depended on concrete `PlayerTakeTurn` and concrete `WhitePlayer`.

### After

- `GameManager` high-level depends on `IBoard`, `ITurnManager`, `IMoveValidator` abstractions, injected via Inspector or `FindAnyObjectByType`. Could be replaced with Zenject DI container.
- `Piece` (high-level domain) depends on `IBoard` abstraction, not concrete `BoardManager`. Allows unit test with mock board.
- `SelectionManager` depends on `IInputService`, `IBoard` (via BoardManager), `ITurnManager` abstractions.
- Low-level `BoardManager` implements `IBoard` and `IPieceMover` abstractions.

Dependency graph:

```
Abstractions (IBoard, IPiece, etc.) defined in Core/
    ^
    | implemented by
BoardManager, Piece, TurnManager, RaycastInputService
    |
    | depended on by
GameManager (high-level) -> depends on abstractions, not concretions.
```

**Benefits**:
- Unit testable: mock `IBoard` with NSubstitute, test `PawnMoveStrategy` without Unity.
- Replace input: `NetworkInputService : IInputService` can replace `RaycastInputService` without changing `SelectionManager`.
- Replace board storage: could have `BitboardManager : IBoard` for performance, same pieces work.

---

## Bonus Principles Applied

### DRY (Don't Repeat Yourself)
- Original Bishop/Rook/Queen had duplicate for-loop `for i<8 add 4 directions`. Now single `SlidingMoveStrategy` with direction injection.

### KISS
- Removed dead code `ChangePiesPosition` loop, `Test` comment, empty `Start()`/`Update()`.

### Composition over Inheritance
- Old: Inheritance only (`Pieces` -> `Bishop` overrides `PossibleMove()`).  
- New: Composition (`Piece` has `IMoveStrategy`). Queen reuses Rook+Bishop directions via composition.

### Fail Fast & Immutability
- `BoardPosition` struct validates in constructor, `IsValid` check, `TryOffset` pattern prevents off-board moves at source.
- `Move` readonly struct.

---

## Summary Table

| Principle | How Enforced | Files |
|-----------|--------------|-------|
| SRP | Each class 1 job | BoardManager, InputService, TurnManager, etc. |
| OCP | Strategy pattern, events | IMoveStrategy, OnTurnChanged, OnPieceMoved |
| LSP | All IPiece substitutable | Piece base fixed, no shadow lists |
| ISP | Small interfaces | IBoard, IPieceMover, IInputService etc. |
| DIP | Depend on abstractions | GameManager depends on IBoard not BoardManager |

This makes codebase maintainable, testable, and ready for AI, multiplayer, or new variants.
