# Legacy Code Analysis - Original Develope Branch

Source: https://github.com/mohammadhossein88/Chess/tree/Develope

## File List (original)

- Assets/script/Board/BoardMannger.cs
- Assets/script/Board/BoardSquares.cs
- Assets/script/Player/BlackPlayer.cs
- Assets/script/Player/PlayerFeature.cs
- Assets/script/Player/PlayerTakeTurn.cs
- Assets/script/Player/WhitePlayer.cs
- Assets/script/piece/Bishop.cs
- Assets/script/piece/King.cs
- Assets/script/piece/Knight.cs
- Assets/script/piece/Pawn.cs
- Assets/script/piece/PieceSelectionView.cs
- Assets/script/piece/Pieces.cs
- Assets/script/piece/Queen.cs
- Assets/script/piece/Rook.cs

## Detailed Issue Breakdown

### 1. BoardMannger.cs

```csharp
public GameObject boardPeace; // typo: Peace vs Piece vs Board root
public List<Pieces> whitePieces...
public List<BoardSquares> squaresList = new ();
public List _elementsList // unused?
private Pieces _playerSelectedPiece;

public void Awake() {
  for (int i=0; i<boardPeace.transform.childCount; i++) {
    var square = boardPeace.transform.GetChild(i).gameObject;
    squaresList.Add(square.GetComponent<BoardSquares>()); // no null check
  }
}

public void PlayerClickOnPiece(GameObject selectedPiece) {
  if (pieceSelectionView.isWhiteTurn) {
    foreach (var piece in whitePieces) {
      if (piece.gameObject.Equals(selectedPiece)) {
        _playerSelectedPiece = piece;
        _playerSelectedPiece.PossibleMove();
        _possibleMoves = _playerSelectedPiece.GetPossibleMove();
        ActivePossibleMoves(_possibleMoves);
        piece.gameObject.transform.position = pieceSelectionView.GetPlayerSelectedPieceNewPosition().position;
      }
    }
  } else {
    foreach (var piece in blackPieces) {
      selectedPiece = pieceSelectionView.GetSelectedPiece(); // overwrites param with null!
      if (piece.gameObject == selectedPiece) { ... }
    }
  }
}

public void ActivePossibleMoves(List<PiecePosition> positions) {
  for ... var square = FindBoardSquare(position);
       square.AcitveSqure(true); // never deactivates old highlights
}

private BoardSquares FindBoardSquare(PiecePosition position) {
  foreach (var squre in squaresList) {
    if (squre.horizontal == position.x) if (squre.vertical == position.y) return squre;
  }
  throw new Exception("Square Not Found"); // throws instead of handling, could crash game
}
```

**Bugs:**
- O(n²) search.
- Moves piece instantly without validation, teleporting.
- Black branch broken due to overwriting selectedPiece with GetSelectedPiece() which returns _piece never set.
- No clear highlights.
- Exception thrown for off-board positions that will always happen because PossibleMove generates off-board.

### 2. BoardSquares.cs

```csharp
public Horizontal horizontal;
public Vertical vertical;
public bool isWhite;
void Start() {} // empty
void Update() {} // empty waste
public void AcitveSqure(bool isAcitve) { transform.GetChild(0).gameObject.SetActive(isAcitve); }
```

- Empty lifecycle methods cost performance.
- GetChild(0) fragile.
- Typo in method name.

### 3. PlayerFeature.cs

```csharp
public class PlayerFeature:MonoBehaviour {
 private PlayerTakeTurn _playerTakeTurn;
 public Dictionary, List> WhitePieces = new (); // INVALID C# syntax! Missing <PieceType, List<Pieces>> ??
 public Dictionary, List> BlackPieces = new ();
 private void Start() { ChangeStatePlayer(new WhitePlayer(this)); }
 public void ChangeStatePlayer(PlayerTakeTurn playerTakeTurn) {
   if(_playerTakeTurn!=null) _playerTakeTurn.PlayerChangeTurn();
   _playerTakeTurn = playerTakeTurn;
   _playerTakeTurn.PlayerChoosePieces();
 }
}
```

- Invalid generic syntax won't compile unless fixed in IDE transient.
- Holds dictionaries but never populates.
- State pattern half-implemented: ChangeStatePlayer calls old state's PlayerChangeTurn (which is empty) then new state's PlayerChoosePieces (also empty).

### 4. PlayerTakeTurn.cs

```csharp
public abstract class PlayerTakeTurn {
 protected PlayerFeature PlayerFeature;
 public PlayerTakeTurn(PlayerFeature playerFeature) { PlayerFeature = playerFeature; }
 public abstract void PlayerChoosePieces();
 public abstract void PlayerMoveThePieces();
 public abstract void PlayerChangeTurn();
}
```

- Forces 3 abstract methods, but implementations leave all empty.
- Holds reference to PlayerFeature creating tight coupling circular.

### 5. WhitePlayer.cs / BlackPlayer.cs

```csharp
public class WhitePlayer:PlayerTakeTurn {
 public WhitePlayer(PlayerFeature pf):base(pf){}
 public override void PlayerChoosePieces(){}
 public override void PlayerMoveThePieces(){}
 public override void PlayerChangeTurn(){}
}
```

- Empty shell. No logic.

### 6. Pieces.cs (Base)

```csharp
public enum PieceType { Knight, Bishop, Rook, Queen, King, Pawn } // Order odd (Knight first)
public enum Horizontal { One=1, Two=2, ... } // Starts at 1, but cast to int used as index? Risk off by 1.
public enum Vertical { A, B, C, D, E, F, G, H }

[Serializable]
public class PiecePosition {
 public Horizontal x;
 public Vertical y;
 public PiecePosition(Horizontal h, Vertical v){ x=h; y=v; }
}

public abstract class Pieces:MonoBehaviour {
 [SerializeField] protected PiecePosition Pposition;
 public PieceSelectionView pieceSelectionView;
 [SerializeField] PieceType _pieceType;
 protected List<PiecePosition> PosibaleMove = new List(); // typo
 public abstract void PossibleMove();
 public void SetPosition(Horizontal x, Vertical y){ Pposition.x=x; Pposition.y=y; }
 public bool Move(Horizontal x, Vertical y){
   foreach (var position in PosibaleMove) if (position.x==x && position.y==y) return true;
   return false;
 }
 public List<PiecePosition> GetPossibleMove() => PosibaleMove;
 public void ChangePiesPosition(Pieces selectedPieces , GameObject selectedPlace ){
   var newPos= pieceSelectionView.GetPlayerSelectedPieceNewPosition();
   var selectedPiece = pieceSelectionView.GetSelectedPiece();
   for (int i=0;i<7;i++){
     if (selectedPieces.gameObject.CompareTag(((int)_pieceType).ToString())){}
   }
 }
}
```

- Namespace pollution (enums outside namespace).
- `PiecePosition` mutable, not validated.
- `PosibaleMove` protected but not cleared between calls, so calling PossibleMove multiple times accumulates duplicates!
- `ChangePiesPosition` dead code, tag comparison weird.

### 7. Bishop.cs, Rook.cs, Queen.cs, King.cs, Knight.cs

Pattern:

```csharp
public class Bishop: Pieces {
 public List<PiecePosition> piecePositions = new List();
 public override void PossibleMove() {
   for (int i=0;i<8;i++) {
     piecePositions.Add(new PiecePosition(Pposition.x+i,Pposition.y+i));
     ...
   }
 }
}
```

- Creates new `piecePositions` list hiding base `PosibaleMove`.
- Adds positions that are off-board: `Pposition.x+i` where x=One=1 +7 =8 => invalid enum value (8) but C# enum allows out-of-range, later FindBoardSquare will throw.
- Includes `i=0` adding current position as possible move (illegal).
- Duplicates: loop 0..7 adds 32 positions but many duplicates when i=0 added 4 times same.
- Pawn is only one correctly using base list but buggy direction.

### 8. Pawn.cs

```csharp
public class Pawn :Pieces {
 public override void PossibleMove() {
   PosibaleMove.Add(new PiecePosition(Pposition.x,Pposition.y+1));
   PosibaleMove.Add(new PiecePosition(Pposition.x,Pposition.y+2));
 }
}
```

- Only moves forward in `y` which is Vertical (file A-H), not rank. So white pawn at A2 moving to A3? But y+1 = B file -> actually moves sideways! Should be x+1.
- No capture logic.
- No color direction (black pawns should move -1).
- No blocking check.
- Accumulates moves without clearing.

### 9. PieceSelectionView.cs

```csharp
public class PieceSelectionView : MonoBehaviour {
 private const int WhiteLayerMask = 6;
 private const int BlackLayerMask = 7;
 public Ray RayCast;
 public Camera Camera;
 public LayerMask layerMask;
 public BoardMannger BoardMannger;
 private bool _isPlayerSelectAPices=false;
 public bool isWhiteTurn=true;
 private Transform _playerSelectedPieceNewPosition;
 private GameObject _piece;
 void Update(){
   if (Input.GetMouseButtonDown(0)){
     var mask = isWhiteTurn ? WhiteLayerMask : BlackLayerMask;
     var a = Input.mousePosition;
     Physics.Raycast(Camera.ScreenPointToRay(a), out RaycastHit hit);
     if (_isPlayerSelectAPices){
       if (hit.collider.gameObject.layer == 3){}
       else if (hit.collider.gameObject.layer==mask){
         var piece = hit.collider.gameObject;
         _isPlayerSelectAPices = true;
         BoardMannger.PlayerClickOnPiece(piece);
       }
     }
     else if (hit.collider.gameObject.layer == mask){
       var piece = hit.collider.gameObject;
       _isPlayerSelectAPices = true;
       BoardMannger.PlayerClickOnPiece(piece);
     }
   }
   if (Input.GetMouseButtonDown(0)&&_isPlayerSelectAPices){
     var a = Input.mousePosition;
     Physics.Raycast(Camera.ScreenPointToRay(a), out RaycastHit hit, 100, 3);
     var piece=hit.transform.gameObject;
     _playerSelectedPieceNewPosition = piece.gameObject.transform;
     _isPlayerSelectAPices = false;
   }
 }
 public GameObject GetSelectedPiece() => _piece;
 public Transform GetPlayerSelectedPieceNewPosition()=>_playerSelectedPieceNewPosition;
}
```

- `_piece` never assigned, GetSelectedPiece returns null always.
- `layerMask` public field unused.
- First raycast has no distance or layermask, hits anything.
- Second block re-checks mouse down same frame, so second logic runs same frame as first? But first set `_isPlayerSelectAPices=true`, second condition also true in same frame (if second if after first?), so it immediately tries to raycast layer 3 and set new position to clicked piece's transform, not square! Actually `hit.transform.gameObject` is the square if layer 3, but code names variable `piece` confusing.
- `Ray` field named `RayCast` but unused.
- `isWhiteTurn` public bool but never toggled in this class (should be in TurnManager). BoardManager also checks it? Duplication.

## Summary of Fixes in Refactor

- Fixed all typos and renamed to meaningful File/Rank.
- Made BoardPosition immutable and validated.
- Introduced Strategy pattern to fix empty move list bug.
- Split input handling into two classes with proper layer masks via Inspector.
- Made piece move generation pure and testable.
- Removed empty methods and dead loops.
- Changed Dictionary syntax error to proper typed dictionaries internally using Dictionary<BoardPosition, IPiece>.
- Made turn management event-driven.
- Added highlighting clear.
- Added validation before moving.
- Removed circular dependencies.
