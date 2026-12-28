# EMPOWERSDGs

**A 3D board game about the 17 Sustainable Development Goals, built with Unity and C#.** The player rolls a die, moves around the board and answers four types of question, from true or false to a task about sustainable shopping. I designed and developed the game in five languages for The Hive, as part of a European youth project.

<p align="center">
  <picture>
    <source media="(prefers-reduced-motion: reduce)" srcset="docs/images/board.webp">
    <img src="docs/images/recording.webp" width="100%" alt="One turn on the 3D board: the die rolls and stops, a card shows the result three, the camera moves to the side of the board and the pawn walks three squares">
  </picture>
</p>
<p align="center"><sub>One turn: the die, its result, the camera and the pawn</sub></p>

**[Play the game on Unity Play](https://play.unity.com/en/games/480ac336-33cd-4c99-99a3-bbfc16c7e6d2/empowersdgs)**

[My contribution](#my-programming-contribution) · [Architecture](#architecture-a-turn-as-a-sequence) · [Code sample in C#](#code-sample)

<table>
  <tr><th align="left" scope="row">Role</th><td>Game Developer, for The Hive</td></tr>
  <tr><th align="left" scope="row">Period</th><td>June to November 2024</td></tr>
  <tr><th align="left" scope="row">Built with</th><td>Unity 2022.3, C#, WebGL</td></tr>
  <tr><th align="left" scope="row">Languages</th><td>English, Greek, Serbian, Spanish, Turkish</td></tr>
  <tr><th align="left" scope="row">Status</th><td>Completed, presented in January 2025 and published on Unity Play</td></tr>
</table>

> [!NOTE]
> This repository is a case study with a separate [code sample in C#](code-sample). The source code of the game is not included, because the game was developed for The Hive and the Unity project contains commercial packs that may not be passed on. The code in `code-sample` was written for this repository, is not part of the game and contains no code from it.

## The game

The board has one square for each of the 17 goals and seven challenge squares between them. Each goal has three questions. When a square has been completed, its colour changes, and a pawn that lands on it again walks on to the next open square. Every roll therefore leads to new questions, and the game ends when all 24 squares have been completed.

| Question | Points |
|---|---|
| True or false, multiple choice | 3 for the right answer |
| Matching | 1 for each right pair |
| Sustainable shopping | 1 for each right product, 3 more if all are right |
| Second attempt after a wrong answer | costs 2 points |

The leaderboard shows the seven best games on the device, ranked by score and then by time. Players who already know the game can run it at double or four times the speed.

<p align="center">
  <img src="docs/images/shopping-cart.webp" width="49%" alt="Sixteen products, from a bamboo toothbrush to a plastic bottle, and a shopping cart for those with the least environmental impact">
  <img src="docs/images/matching.webp" width="49%" alt="A fact about hunger is dragged to the matching region. The first pair is correct and has turned green">
</p>

## My programming contribution

| Part of the game | What I developed | Technical implementation |
|---|---|---|
| Die | The physics-based die and the detection of its result | A random impulse and torque on a rigid body. When the body sleeps, the highest of six markers is the result |
| Movement and camera | The movement on the board and a camera that follows the player around its four sides | Coroutines that wait for each other, and an event at each corner to which the camera responds |
| Questions | Four types of question, with an explanation after each answer | A separate component for each type, with the same cycle. Matching and shopping use the drag events of the Unity interface system |
| Score | The score and the leaderboard | The seven best games, sorted by score and then by time, stored on the device |
| Languages and browser | The game in five languages and the version for the browser | Localised texts and a WebGL build |

Most of the 3D models and interface graphics come from asset stores.

## Architecture: a turn as a sequence

```mermaid
flowchart TB
    subgraph die["The die"]
        direction LR
        focus["The camera moves<br>to the pawn"] --> roll["The die rolls<br>until it is at rest"] --> card["A card shows<br>the result"]
    end
    subgraph board["The board"]
        direction LR
        side["The camera moves to<br>the side of the board"] --> walk["The pawn walks to<br>an open square"]
    end
    subgraph quiz["The question"]
        direction LR
        question["The question opens"] --> explanation["Points and<br>explanation"]
    end
    die --> board --> quiz
```

A turn consists of steps that have to wait for each other: the camera, the die, the result, the pawn and the question. I implemented it as a sequence of coroutines, in which each step starts only after the previous one has finished. The player can roll again only when the sequence is complete, so two turns never overlap.

## A die with real physics

In many digital games the result of a die is chosen first, and an animation then ends on it. Here the die receives a random push and spin, bounces on the board and comes to rest on its own.

Each of its six faces has a marker. The game waits until the physics engine reports that the die is at rest and then compares the height of the markers. **The highest one is the result.**

<p align="center">
  <img src="docs/images/roll.webp" width="80%" alt="The die has stopped on the board, and its result, five, is shown on a card above it">
</p>

## A camera with four positions

The camera has a fixed position for each side of the board. When the pawn turns at a corner, it raises an event, and the camera moves smoothly to the next side. The pawn does not know the camera: it only reports that it has turned. This keeps the movement and the view separate.

After the steps of the die, the pawn looks at the square below it. If the square is a corner or has already been completed, it continues to the next open one.

<p align="center">
  <img src="docs/images/side.webp" width="80%" alt="The side of the board with goals 1 to 5: the square of goal 3, where the pawn stands, has turned black after its questions">
</p>

## Four types of question, one cycle

True or false, multiple choice, matching and shopping are separate components, but they follow the same cycle: the question, the answer in green or red, an explanation with a link to more information, and then the choice to continue. After a wrong answer the player can pay two points for a second attempt, provided that they have them. The score never falls below zero.

<p align="center">
  <img src="docs/images/answer.webp" width="80%" alt="After a correct answer the score has increased by three, and a short text explains goal 3, with a link to more information">
</p>

## A decision and its cost

The leaderboard is stored on the device. It needs no account and no server, and in return it compares only games that were played on the same device.

## Code sample

[![Code sample](https://github.com/IliasPis/empowersdgs-board-game/actions/workflows/code-sample.yml/badge.svg)](https://github.com/IliasPis/empowersdgs-board-game/actions/workflows/code-sample.yml)

The folder [`code-sample`](code-sample) contains a small C# library for **a complete turn that can be tested without a scene**: a die that is read from its rotation, the way around the board and steps that wait for each other. It has 33 tests, which include 300 complete games and 60,000 random rotations of the die.

| Topic | Code | Tests |
|---|---|---|
| The number on a die, from its rotation alone | [`Die`](code-sample/src/BoardTurn/Dice/Die.cs) | [`DieTests`](code-sample/tests/BoardTurn.Tests/DieTests.cs) |
| The end of a roll, without being misled by a bounce | [`RestDetector`](code-sample/src/BoardTurn/Dice/RestDetector.cs) | [`RestDetectorTests`](code-sample/tests/BoardTurn.Tests/RestDetectorTests.cs) |
| The way on a board with completed squares | [`Ring`](code-sample/src/BoardTurn/Board/Ring.cs) | [`RingTests`](code-sample/tests/BoardTurn.Tests/RingTests.cs) |
| Steps that wait for each other | [`Sequence`](code-sample/src/BoardTurn/Sequencing/Sequence.cs) | [`SequenceTests`](code-sample/tests/BoardTurn.Tests/SequenceTests.cs) |
| A complete game | [`Game`](code-sample/src/BoardTurn/Game.cs) | [`GameTests`](code-sample/tests/BoardTurn.Tests/GameTests.cs) |

```bash
cd code-sample
dotnet test
dotnet run --project demo
```

The [documentation of the sample](code-sample/README.md) explains the structure, the decisions and the limits.

## Credits and funding

- **Responsible for the game within the project:** [The Hive](https://thehivegroup.eu/empowersdgs/)
- **Partners of the project:** Asociación Ahora ONG (Spain), The Hive (Greece), ARKA Fondacija (Serbia) and İlk Sen Ol Gençlik Hareketi Derneği (Türkiye)
- **Interface graphics:** GUI Pro by Layer Lab
- **Localisation tool:** I2 Localization by Inter Illusion

EmpowerSDGs: Gaming for Global Impact, co-funded by the European Union (Erasmus+ 2023-3-ES02-KA210-YOU-000181358).

Funded by the European Union. Views and opinions expressed are however those of the author(s) only and do not necessarily reflect those of the European Union or the European Education and Culture Executive Agency (EACEA). Neither the European Union nor EACEA can be held responsible for them.

Text © 2026 Ilias Pisanos. The game, its content, its graphics and the logos belong to their respective owners. The code sample has [its own licence](code-sample/LICENSE).
