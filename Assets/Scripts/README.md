# Chess - Cleaned Architecture

> Refactored from [mohammadhossein88/Chess Develope branch](https://github.com/mohammadhossein88/Chess/tree/Develope) - Full SOLID rework with separated concerns.

## 🎯 What was wrong with old code?

| Issue | Example |
|-------|---------|
| **Naming & Typos** | `BoardMannger`, `boardPeace`, `PosibaleMove`, `AcitveSqure`, `Pposition`, `ChangePiesPosition` |
| **Wrong Collection Population** | `Bishop`, `Rook`, `Queen`, `King`, `Knight` all added moves to local `piecePositions` list, but `GetPossibleMove()` returned `PosibaleMove` → always empty! Only `Pawn` worked. |
| **Swapped Coordinates** | `Horizontal One..Eight` = ranks, `Vertical A..H` = files, but code used `Pposition.y+1` for pawn forward move → moves on file, not rank. |
| **God Classes** | `PieceSelectionView` did input, raycast, camera, board, turn management in one Update(). |
| **Magic Numbers** | Layers 3,6,7 hardcoded without names. |
| **Dead Code** | `Pieces.ChangePiesPosition` loops 7 times comparing `CompareTag(((int)_pieceType).ToString())` doing nothing. |
| **Broken State Pattern** | `PlayerFeature` + `PlayerTakeTurn` with empty `WhitePlayer`/`BlackPlayer` overrides, never used `WhitePieces` dictionary (broken generic syntax `Dictionary, List>`). |
| **No Encapsulation** | `BoardMannger.PlayerClickOnPiece` moved piece immediately via `transform.position = GetPlayerSelectedPieceNewPosition()` before validating move. |

---

## ✅ New Clean Architecture

```
Assets/Scripts/
├── Core/
│   ├── Enums/           PieceType, PieceColor, File (A-H), Rank (1-8)
│   ├── ValueObjects/    BoardPosition (immutable), Move
│   └── Interfaces/      IBoard, IPiece, IMoveStrategy, ITurnManager, IInputService, etc.
├── Board/
│   ├── BoardSquare.cs          Replaces BoardSquares, typo fixed AcitveSqure->SetHighlight
│   └── BoardManager.cs         Replaces BoardMannger, implements IBoard + IPieceMover
├── Pieces/
│   ├── Base/Piece.cs           Abstract base, strategy injection
│   ├── MoveStrategies/         Strategy pattern for each movement type
│   └── Implementations/       Bishop, King, Knight, Pawn, Queen, Rook
├── Players/
│   ├── TurnManager.cs          Event-driven turn switching
│   ├── Player.cs               HumanPlayer, WhitePlayer, BlackPlayer, AIPlayer extensible
│   └── PlayerManager.cs        Replaces buggy PlayerFeature
├── Input/
│   └── InputService.cs         RaycastInputService + SelectionManager (SRP split)
├── Game/
│   ├── GameManager.cs          Facade orchestrating all systems
│   └── Rules/ChessRulesValidator.cs  Check/checkmate logic separated
└── Presentation/
    ├── PieceView.cs            Visual only
    └── SquareHighlighter.cs    Fancy highlight with pulse
```

### How System Works (High Level Flow)

1. **Init**  
   `BoardManager.Awake()` scans `boardRoot` children for `BoardSquare`s, builds `Dictionary<BoardPosition, BoardSquare>` and `Dictionary<BoardPosition, IPiece>`. This is O(1) lookup vs original O(n) linear search in `FindBoardSquare()` that threw exception if not found.

2. **Turn Start**  
   `TurnManager` starts with `White`. `PlayerManager` creates `WhitePlayer` and `BlackPlayer` as pure domain objects (not MonoBehaviour). `OnTurnChanged` event notifies UI/AI.

3. **Input Loop**  
   `RaycastInputService.Update()` does **one** raycast per click (original had 2 `GetMouseButtonDown` checks that could double-fire).  
   - Hits piece layer → `OnPieceSelected(IPiece)`  
   - Hits square layer → `OnSquareSelected(IBoardSquare)`  
   Layers are set via Inspector (`LayerMask`) not magic ints.

4. **Selection**  
   `SelectionManager` subscribes to input events:  
   - If selected piece color != current turn → if has selection and clicked enemy piece = attempt capture, else ignore.  
   - If same piece clicked again → deselect.  
   - Otherwise → `BoardManager.ShowPossibleMoves(piece)` which highlights squares via `BoardSquare.SetHighlight(true)`.  

   Original bug: `PlayerClickOnPiece` immediately moved piece to `GetPlayerSelectedPieceNewPosition()` which was set in a *second* `if(Input.GetMouseButtonDown)` block later in same frame, causing null or stale position.

5. **Move Validation & Execution**  
   `piece.GetPossibleMoves(IBoard)` delegates to injected `IMoveStrategy`:  
   - `SlidingMoveStrategy` for Bishop/Rook/Queen (ray loop stops on ally, includes enemy capture then stop)  
   - `KnightMoveStrategy` L-jumps, ignores blocking  
   - `KingMoveStrategy` 8 neighboring  
   - `PawnMoveStrategy` forward 1, forward 2 from start, diagonal capture only if enemy present. Fixed original bug where pawn moved sideways.

   `BoardManager.TryMove(piece, target)` checks `CanMoveTo`, handles capture (removes from lists, disables GameObject), updates dictionaries, moves transform, fires `OnPieceMoved(Move)`.

6. **Game Over Check**  
   `GameManager` listens to `OnPieceMoved`, asks `ChessRulesValidator`:  
   - `IsInCheck` → find king, see if any enemy attacks it  
   - `IsCheckmate` → in check + no legal moves  
   - `IsStalemate` → not in check + no moves  

   If over, fires `OnGameOver` for UI.

7. **Turn Switch**  
   On successful move, `SelectionManager` calls `TurnManager.SwitchTurn()`.

---

## SOLID Mapping

**S - Single Responsibility:**  
- `BoardManager`: board state only  
- `RaycastInputService`: input only  
- `SelectionManager`: selection state only  
- `TurnManager`: turn only  
- `PawnMoveStrategy`: pawn move logic only  
- `PieceView`: visuals only

**O - Open/Closed:**  
Want new piece? Create new `IMoveStrategy` and `Piece` subclass. No need to modify `BoardManager`. Example: `Amazon` (queen+knight) → `CompositeMoveStrategy` combining 2 strategies.

**L - Liskov Substitution:**  
Any `IPiece` can be used via `IBoard.GetPieceAt`. `WhitePlayer`, `BlackPlayer`, `AIPlayer` all substitutable via `IPlayer`. Old code broke LSP because `Bishop` populated wrong list causing `GetPossibleMove()` to return empty while base claimed to have moves.

**I - Interface Segregation:**  
Split `IBoard` (query), `IPieceMover` (command), `IBoardSquare` (data), `ITurnManager`, `IInputService` - clients depend only on what they use. Old `PlayerTakeTurn` forced 3 methods even when empty.

**D - Dependency Inversion:**  
High-level `GameManager` depends on `IBoard`, `ITurnManager`, `IMoveValidator` abstractions, not concretes. Pieces depend on `IBoard` abstraction, not `BoardMannger` concrete. Allows mocking for unit tests.

---

## 🔄 Migration Guide for Your Unity Scene

1. Rename GameObjects:
   - `BoardMannger` component → `BoardManager`
   - `BoardSquares` → `BoardSquare`
   - Fix `boardPeace` field assignment to `boardRoot`

2. Input:
   - Remove old `PieceSelectionView` from scene
   - Add `RaycastInputService` + `SelectionManager` to an empty `InputController` GameObject
   - Assign `pieceLayerMask` = WhitePiece (6) + BlackPiece (7), `squareLayerMask` = Board layer (3) via Inspector, not code.

3. Pieces:
   - Replace scripts on prefabs: `Bishop`, `Rook`, etc. now in namespace `Chess.Pieces.Implementations`. Keep `Piece` base if custom, but set `Initialize()` method.
   - Ensure each piece prefab has `PieceView` if you want selection materials.

4. Turn:
   - Replace `PlayerFeature` with `PlayerManager` + `TurnManager`.

5. Board Squares:
   - Assign highlight child to `highlightObject` field (old code used `transform.GetChild(0)` implicitly - now explicit).

---

## 🧪 How to Test Without Unity Play Mode

Core logic (ValueObjects, MoveStrategies) has no Unity dependency (except MonoBehaviour bridge). You can unit test:

```csharp
var boardMock = new Mock<IBoard>();
boardMock.Setup(b => b.IsOccupiedByAlly(It.IsAny<BoardPosition>(), It.IsAny<PieceColor>())).Returns(false);
var pawnStrategy = new PawnMoveStrategy();
var pos = new BoardPosition(File.E, Rank.Two);
var moves = pawnStrategy.GenerateMoves(pos, PieceColor.White, boardMock.Object);
// Should contain E3, E4
```

---

## 📄 Documentation per File

Each `.cs` file includes XML doc summaries explaining:
- What SOLID principle it demonstrates
- What bug it fixes from original
- How to extend it

See `Docs/ARCHITECTURE.md` and `Docs/SOLID_EXPLANATION.md` for deeper dives.

---

## Legacy Compatibility

Some obsolete wrappers kept:
- `BoardSquare.AcitveSqure(bool)` → calls `SetHighlight`
- `BoardManager.PlayerClickOnPiece(GameObject)` → calls `ShowPossibleMoves`
- `BoardManager.WhitePieces`, `BlackPieces` properties exposed

Marking `[Obsolete]` so you can gradually migrate.

Enjoy clean chess! ♟️
