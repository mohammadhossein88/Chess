# Architecture Deep Dive

## Original Dirty Flow (Buggy)

```
Update() in PieceSelectionView:
  if MouseDown(0):
    raycast -> if _isPlayerSelectAPices:
                 layer 3? do nothing (empty if)
                 else if layer==mask: call BoardMannger.PlayerClickOnPiece(piece)
               else if layer==mask: same call

  if MouseDown(0) && _isPlayerSelectAPices:   // SECOND check same frame!
    raycast with mask=3 distance 100, hit.transform -> _playerSelectedPieceNewPosition = hit.transform
    _isPlayerSelectAPices = false

-> Race condition: PlayerClickOnPiece tries to move piece to GetPlayerSelectedPieceNewPosition()
   but that position was set AFTER in second block OR from previous click, causing teleport to old square.

BoardMannger.PlayerClickOnPiece(GameObject selectedPiece):
  if isWhiteTurn:
    loop whitePieces: if piece.gameObject.Equals(selectedPiece):
       _playerSelectedPiece = piece
       _playerSelectedPiece.PossibleMove() -> adds to piecePositions (wrong list) OR PosibaleMove (pawn only)
       _possibleMoves = GetPossibleMove() -> empty for all except pawn!
       ActivePossibleMoves()
       piece.transform.position = pieceSelectionView.GetPlayerSelectedPieceNewPosition().position // moves instantly without validation!
  else:
    black loop: selectedPiece = GetSelectedPiece() -> _piece never assigned! So null, loop fails.
```

## New Clean Flow

### Sequence Diagram (Piece Move)

```
User Click -> RaycastInputService
   |
   |--OnPieceSelected(IPiece)
   v
SelectionManager.HandlePieceSelected
   |
   |--if not turn -> check capture attempt or reject
   |--if same piece -> ClearSelection
   |--else SelectPiece(piece)
           |
           v
         BoardManager.ShowPossibleMoves(piece)
           piece.GetPossibleMoves(IBoard) -> Strategy.GenerateMoves()
           for each pos: BoardSquare.SetHighlight(true)

User Click Square -> RaycastInputService
   |
   |--OnSquareSelected(IBoardSquare)
   v
SelectionManager.HandleSquareSelected
   |
   |--AttemptMove(target)
           |
           v
         BoardManager.TryMove(piece, target)
           |
           |--piece.CanMoveTo(target, board) ? No -> return false, log Invalid
           |--Yes: handle capture dict removal
           |--Update _pieceByPos, piece.SetPosition, piece.MarkAsMoved
           |--Move transform (or PieceView.MoveTo for smooth)
           |--OnPieceMoved(Move) event
           v
         GameManager.OnPieceMoved
           validator.IsCheckmate / IsStalemate / IsInCheck
           if game over -> OnGameOver(Winner)
           v
         TurnManager.SwitchTurn() -> OnTurnChanged event

BoardManager.ClearHighlights() -> all squares SetHighlight(false)
SelectionManager.ClearSelection() -> _selectedPiece = null
```

### Class Diagram

```
IBoard <|.. BoardManager
IBoard --> IBoardSquare : contains
IBoard --> IPiece : queries

IPiece <|.. Piece (MonoBehaviour)
Piece o-- IMoveStrategy : composition
Piece <|-- Pawn, Knight, Bishop, Rook, Queen, King

IMoveStrategy <|.. SlidingMoveStrategy, KnightMoveStrategy, KingMoveStrategy, PawnMoveStrategy

ITurnManager <|.. TurnManager
IPlayer <|.. PlayerBase <|-- HumanPlayer <|-- WhitePlayer, BlackPlayer
                                    <|-- AIPlayer

IInputService <|.. RaycastInputService
IPieceSelectionService <|.. SelectionManager

IGameStateService <|.. GameManager
GameManager o-- IBoard, ITurnManager, IMoveValidator

IMoveValidator <|.. ChessRulesValidator
IPieceMover <|.. BoardManager
```

### Dependency Graph (DIP)

```
Presentation (PieceView, SquareHighlighter) -> depends on nothing (pure view)

Game (GameManager) -> depends on Interfaces (IBoard, ITurnManager, IMoveValidator) 
                     NOT on concrete BoardManager etc.

Board (BoardManager) -> depends on IBoard (itself) + IPiece interface

Pieces -> depend on IBoard + IMoveStrategy abstractions

Input -> depends on IBoard + IPiece + ITurnManager via events, not direct calls

=> High-level modules do NOT depend on low-level details, both depend on abstractions.
```

### Data Structure Improvements

Original:
- `List<BoardSquares> squaresList` linear searched each time O(n) to find square, throwing exception if not found.
- `List<Pieces> whitePieces` Eq comparison via `Equals` vs `==` inconsistent.

New:
- `Dictionary<BoardPosition, BoardSquare> _squareByPos` O(1) lookup
- `Dictionary<BoardPosition, IPiece> _pieceByPos` O(1) occupied checks
- `BoardPosition` is immutable value object with `IsValid`, `TryOffset` preventing off-board generation at source, instead of generating invalid positions then failing later.

### Thread Safety / Testability

- ValueObjects (`BoardPosition`, `Move`) are structs / readonly, safe to pass around.
- MoveStrategies are pure functions (no MonoBehaviour), unit-testable.
- BoardManager is MonoBehaviour only for Unity lifecycle, but core lookup uses dictionaries which can be mocked via IBoard interface for tests.
- TurnManager exposes event `OnTurnChanged` instead of direct method call `ChangeStatePlayer` that had null check.

### Extension Points

- **Add Fairy Piece**: Create `AmazonMoveStrategy : IMoveStrategy` combining queen + knight offsets, create `Amazon : Piece` returning that strategy. No modification to BoardManager.
- **Add AI**: Implement `AIPlayer` logic, subscribe to `OnTurnChanged`, if current turn is AI and `IsHuman==false`, call minimax using `IBoard` and `IPieceMover.TryMove`.
- **Add En Passant/Castling**: Extend `ChessRulesValidator` and `PawnMoveStrategy`/`KingMoveStrategy` to accept extra board state (history). Because of OCP, create decorator `CastlingMoveStrategy` wrapping `KingMoveStrategy`.
- **Add Network Multiplayer**: Replace `RaycastInputService` with `NetworkInputService` that implements same `IInputService` interface, fires `OnPieceSelected` from network packets.

### Performance

- Old: For each piece selection, `PossibleMove()` generated up to 32 positions (some duplicates, some off-board because loop `i<8` including `i=0`), then `ActivePossibleMoves` looped and did linear `FindBoardSquare` O(64) per position => O(32*64)=2048 operations per click.
- New: Sliding strategy stops early on block, `Dictionary` lookup O(1). Worst case Queen empty board generates 27 moves, each O(1) => 27 operations.

---

## File-by-File Doc

See source files for XML comments. Key files:

- **BoardPosition.cs**: Explains why we renamed Horizontal/Vertical to File/Rank and made it immutable.
- **SlidingMoveStrategy.cs**: Shows Strategy + Factory pattern.
- **Piece.cs**: Explains Template Method + Composition over Inheritance.
- **BoardManager.cs**: Explains how it fixes BoardMannger bugs and SRP.
- **RaycastInputService.cs**: Explains magic number removal and single raycast per frame.
