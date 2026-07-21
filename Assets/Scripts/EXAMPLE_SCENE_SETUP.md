# Example Scene Setup (Unity Inspector)

## 1. Board Hierarchy

```
BoardRoot (Transform, tag: Board)
├── A1 (BoardSquare - File=A, Rank=One, isWhite=true, highlight child)
├── B1 (BoardSquare - File=B, Rank=One, isWhite=false)
├── ... up to H8
├── White Pieces Parent
│   ├── White King (Piece type=King, color=White, Position=E1) + Rigidbody + Collider (Layer=WhitePiece=6)
│   ├── White Queen etc.
│   └── ...
└── Black Pieces Parent
    ├── Black King etc. Layer=BlackPiece=7
```

- Each square has BoxCollider (Layer=Board=3) + BoardSquare component.
- Each square has child Cube/Plane as highlight indicator (inactive by default).
- Each piece has Collider, Rigidbody (kinematic), Piece implementation (e.g., King.cs) + PieceView.

## 2. GameObject: GameManager

Add `GameManager`, `BoardManager`, `PlayerManager`, `TurnManager`

Inspector for BoardManager:
- BoardRoot: drag BoardRoot transform
- Squares: auto-filled if empty, or drag all 64 squares
- WhitePieces: drag all white Piece components
- BlackPieces: drag all black Piece components

## 3. GameObject: InputController

Add `RaycastInputService` + `SelectionManager`

Inspector for RaycastInputService:
- MainCamera: main camera
- PieceLayerMask: include WhitePiece (6) + BlackPiece (7)
- SquareLayerMask: Board (3)
- RayDistance: 100

Inspector for SelectionManager:
- BoardManager: reference
- TurnManager: reference

## 4. Camera

Main Camera with PhysicsRaycaster not needed, we use manual Physics.Raycast.

## 5. Layers Setup

- Layer 3: BoardSquare
- Layer 6: WhitePiece
- Layer 7: BlackPiece

This replaces magic numbers 3,6,7 previously hardcoded.

## 6. Play Flow Test

1. Press Play.
2. White's turn.
3. Click White Pawn at E2 -> should highlight E3, E4 (if empty).
4. Click E4 -> pawn moves, turn switches to Black.
5. Click Black Pawn etc.
6. Capture: click your piece, then click square occupied by enemy.

Debug logs show: `[Input] Piece selected`, `[TurnManager] Turn switched`, etc.

---

## Code Snippet to Initialize Board Procedurally (instead of manual placement)

```csharp
public class BoardFactory : MonoBehaviour {
  public GameObject squarePrefab;
  public GameObject[] whitePiecePrefabs; // in order King, Queen, etc? Better mapping
  public BoardManager boardManager;

  void Start() {
    for (int file=0; file<8; file++) {
      for (int rank=0; rank<8; rank++) {
        var go = Instantiate(squarePrefab, new Vector3(file, 0, rank), Quaternion.identity, boardManager.transform);
        var sq = go.GetComponent<BoardSquare>();
        sq.Initialize((File)file, (Rank)rank, (file+rank)%2==0);
      }
    }
    // Spawn pieces via Piece.Initialize method.
  }
}
```

This factory would further enforce SRP: BoardManager no longer scans hierarchy, Factory creates squares.

