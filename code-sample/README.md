# Code sample: a turn on a board, without an engine

A small C# library for a board game with a physical die, with its tests and a demo. It reads the number from the rotation of the die, finds the way of the pawn on the board and runs a turn as a sequence of steps that wait for each other. All of it can be tested without a scene, a camera or a single frame.

> [!NOTE]
> This code was written for this repository in December 2026. It is not part of EMPOWERSDGs and contains no code from the game. It is a general solution for problems that the game also has: a die that nobody controls, a board with completed squares, and a turn with many steps.

## What it shows

| Topic | Code | Tests |
|---|---|---|
| The number on a die, from its rotation alone | [`Die`](src/BoardTurn/Dice/Die.cs) | [`DieTests`](tests/BoardTurn.Tests/DieTests.cs) |
| The end of a roll, without being misled by a bounce | [`RestDetector`](src/BoardTurn/Dice/RestDetector.cs) | [`RestDetectorTests`](tests/BoardTurn.Tests/RestDetectorTests.cs) |
| The way on a board with completed squares | [`Ring`](src/BoardTurn/Board/Ring.cs) | [`RingTests`](tests/BoardTurn.Tests/RingTests.cs) |
| Steps that wait for each other | [`Sequence`](src/BoardTurn/Sequencing/Sequence.cs), [`Wait`](src/BoardTurn/Sequencing/Wait.cs) | [`SequenceTests`](tests/BoardTurn.Tests/SequenceTests.cs) |
| A complete game, played 300 times in the tests | [`Game`](src/BoardTurn/Game.cs) | [`GameTests`](tests/BoardTurn.Tests/GameTests.cs) |

## How it works

```mermaid
flowchart LR
    throw["Throw<br>the die"] --> rest{"Is it<br>at rest?"}
    rest -->|"not yet"| rest
    rest -->|"yes"| flat{"Does it<br>lie flat?"}
    flat -->|"it leans"| throw
    flat -->|"yes"| move["Move the pawn,<br>turn the camera<br>at each corner"] --> ask["Ask the<br>question"] --> close["Close<br>the square"]
```

1. **The die is read and not calculated in advance.** Each face has a direction. After the roll, the face that points upwards is the result. If the best face is tilted by more than about 11 degrees, the die leans against something and is thrown again.
2. **Slow is not the same as still.** At the top of a bounce the speed is almost zero. The die counts as at rest only after ten slow steps of the physics in a row.
3. **A turn reads like a story.** `Game.PlayTurn` describes the turn from top to bottom, although it is spread over hundreds of frames. This works with iterators, as in the coroutines of Unity.
4. **The game talks to an interface.** `ITable` stands for the camera, the die, the pawn and the question. In an engine this is the scene. In the tests it is a simulation that plays a whole game in a few milliseconds.

## Decisions

- **Rotation instead of markers.** The game itself compares the height of six markers on the die. This sample answers the same question from the rotation, so it needs no objects in a scene and can be tested with 60,000 random rotations.
- **The time left over from a step is kept.** If a wait ends in the middle of a frame, the rest of the frame belongs to the next step. A sequence therefore has the same length at 24 and at 240 frames per second.
- **Limits.** The sample reads a die but does not simulate its physics. That remains the task of the engine.

## Run it

```bash
cd code-sample
dotnet test
dotnet run --project demo
```

You need the .NET SDK, version 10 or newer. The library has no dependencies and no reference to an engine. It targets .NET Standard 2.1 and C# 9, which are the versions that Unity 2022.3 supports.

<details>
<summary>Output of the demo</summary>

```text
The first two turns on a board with twelve squares
  Turn 1
   0.0 s  The die rolls and lies flat
   2.3 s  The pawn is on square 1
   2.6 s  The pawn is on square 2
   2.6 s  The question of square 2 opens
   9.8 s  The player has answered
  Turn 2
   9.8 s  The die rolls and leans against the edge
  11.8 s  The die rolls and lies flat
  14.1 s  The pawn is on square 3
  14.9 s  The camera shows side 2
  15.2 s  The pawn is on square 4
  15.2 s  The question of square 4 opens
  19.7 s  The player has answered

1,000 complete games: 12 turns each, one for every square.
1,291 of 13,291 throws ended with a leaning die and were repeated.
```

</details>
