# ChessCleaned Unit Tests - NUnit + FluentAssertions

This test suite covers **core logic** without Unity dependencies, following SOLID and clean testing practices.

## Stack

- **NUnit 4.2.2** - Test framework (`[TestFixture]`, `[Test]`, `[TestCase]`)
- **FluentAssertions 8.2.0** - Expressive assertions like `result.Should().BeTrue()`, `moves.Should().Contain(...)`
- **NSubstitute** - Available for mocking if needed (currently using `FakeBoard` hand-written fakes, which is preferred for simple cases per SOLID)
- **No Unity required** - All tested code is pure C#: `BoardPosition`, `Move`, `MoveStrategies`, `ChessRulesValidator`

## Test Projects

```
ChessCleaned.Tests/
├── ChessCleaned.Tests.csproj           # References core source via <Compile Link>
├── Fakes/
│   └── FakeBoard.cs                    # In-memory IBoard implementation
├── Core/ValueObjects/
│   ├── BoardPositionTests.cs           # 12 tests - validation, TryOffset, equality, ToString, 64 squares
│   └── MoveTests.cs                    # 5 tests - construction, capture, promotion, ToString
├── Pieces/MoveStrategies/
│   ├── SlidingMoveStrategyTests.cs     # 10 tests - Rook/Bishop/Queen empty/blocked/capture/off-board
│   ├── KnightMoveStrategyTests.cs      # 7 tests - B1=3 moves, center=8, corner 2, jump over, ally block, capture
│   ├── KingMoveStrategyTests.cs        # 7 tests - E1=5, center 8, corner 3, blocked, capture
│   └── PawnMoveStrategyTests.cs        # 11 tests - white E2->E3,E4, black E7->E6,E5, blocked, capture, direction
└── Game/
    ├── ChessRulesValidatorTests.cs     # 8 tests - IsInCheck (rook, blocked, knight), IsValidMove, checkmate/stalemate
    └── TurnManagerTests.cs             # 5 tests - initial white, switching, IsMyTurn logic
```

**Total: ~65 unit tests**

## How to Run (local machine with .NET 8)

```bash
cd /home/user/
dotnet test ChessCleaned.Tests/ChessCleaned.Tests.csproj --logger "console;verbosity=detailed"
```

If dotnet not installed:

```bash
# Install .NET 8 SDK (Ubuntu/Debian example)
wget https://dot.net/v1/dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --channel 8.0
export PATH=$HOME/.dotnet:$PATH
dotnet test
```

## For Unity Test Runner

These tests can also be copied into Unity under `Assets/Tests/Editor/` with assembly definition referencing `nunit.framework` (Unity includes NUnit). FluentAssertions requires adding via NuGet or UPM:

- Add `com.unity.nuget.newtonsoft-json` dependency (FluentAssertions needs it)  
- Or use Unity's built-in `Assert` if you don't want FluentAssertions, but recommended to keep FluentAssertions for readability.

Alternatively, keep this as separate .NET project for CI (GitHub Actions) - no Unity engine needed, fast.

## FluentAssertions Examples Used

```csharp
// Equality
pos.File.Should().Be(File.E);

// Containment
moves.Should().Contain(new BoardPosition(File.E, Rank.Four));

// Count
moves.Should().HaveCount(14);

// Not contain
moves.Should().NotContain(rookPos);

// Boolean
result.Should().BeTrue();
result.Should().BeFalse();

// Exception
act.Should().Throw<ArgumentOutOfRangeException>();

// String contains
str.Should().Contain("A1");
```

## Coverage Goals

- **BoardPosition**: 100% - critical value object, all branches tested (valid/invalid, offset on/off board)
- **MoveStrategies**: ~95% - each strategy tested for empty board, blocked by ally, capture enemy, edge cases, off-board never generated
- **ChessRulesValidator**: ~80% - check detection, blocking, stalemate; full checkmate needs integration test with full board

## Next Steps

- Add `BoardManagerIntegrationTests` using Unity Test Framework (PlayMode) to test `TryMove`, `ShowPossibleMoves`, `ClearHighlights`
- Add `SelectionManagerTests` mocking `IInputService` and `IBoard`
- Add property-based tests (FsCheck) for random board positions to ensure no off-board moves ever generated

## Mapping to SOLID

These tests **enforce LSP and OCP**:

- If someone adds new `IMoveStrategy`, they must implement tests similar to sliding/knight - ensures it respects `IBoard` abstraction
- FakeBoard shows DIP - strategies depend on IBoard, not concrete BoardManager, so we can inject fake for testing
- BoardPosition tests ensure immutability and value object semantics

Enjoy green ticks! ✅

