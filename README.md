# Pong

Small Unity 2D Pong clone focused on clean gameplay structure, simple physics, input abstraction, score events, and CPU/player paddle configuration.

This is not meant to be a flagship senior portfolio piece. Its value is as a compact practice project that shows discipline in small-system decomposition: movement is separated from input, goals raise events, the game controller wires the round flow, and ball behavior is configurable through serialized values.

## Portfolio Focus

This project is useful evidence for:

- Unity/C# gameplay fundamentals
- Event-driven score flow
- Player-vs-CPU setup
- Simple AI paddle input
- Separating input providers from paddle movement
- Tunable ball bounce behavior
- Small scene/gameplay organization

## Current Technical Highlights

### Input Abstraction

Paddles consume the `IPaddleInput` interface instead of directly checking keyboard/controller input.

This allows the same `Paddle` component to work with:

- `PlayerPaddleInput` for Input System-driven player control
- `AIPaddleInput` for CPU tracking behavior

### Paddle Movement

`PaddleMovement` owns vertical movement, velocity tracking, bounds clamping, and reset behavior.

The paddle itself stays thin and delegates motion details to the movement component.

### Ball Behavior

`Ball` and `BallMovement` separate collision/bounce decisions from low-level Rigidbody2D velocity control.

Current behavior includes:

- serve direction
- paddle-position influence on bounce angle
- paddle-velocity influence
- speed increase after paddle hits
- max speed clamp
- wall reflection
- reset and relaunch flow

### Scoring And Round Flow

`Goal` raises a `BallEntered` event when the ball enters a scoring area.

`GameController` subscribes to both goals, updates score through `ScoreKeeper`, resets the ball, and launches the next serve.

## Key Source Locations

| Area | Files |
| --- | --- |
| Ball behavior | `Assets/Pong/Scripts/Ball/Ball.cs`, `Assets/Pong/Scripts/Ball/BallMovement.cs` |
| Paddle behavior | `Assets/Pong/Scripts/Paddle/Paddle.cs`, `Assets/Pong/Scripts/Paddle/PaddleMovement.cs` |
| Input providers | `Assets/Pong/Scripts/Input/PlayerPaddleInput.cs`, `Assets/Pong/Scripts/Input/AIPaddleInput.cs` |
| Game flow | `Assets/Pong/Scripts/GameController/GameController.cs` |
| Scoring | `Assets/Pong/Scripts/Goal/Goal.cs`, `Assets/Pong/Scripts/ScoreKeeper/*` |
| Scene | `Assets/Pong/Scenes/Gameplay.unity` |

## Running The Project

1. Install Unity `6000.3.5f2` or a compatible Unity 6 editor.
2. Clone the repository.
3. Open the project folder in Unity.
4. Open `Assets/Pong/Scenes/Gameplay.unity`.
5. Press Play.

## What I Would Improve Next

- Add a lightweight start/restart menu.
- Add match-winning state and reset input.
- Add difficulty settings for CPU paddle tracking.
- Add a few Play Mode tests for scoring, reset, and serve direction.
- Add a short gameplay GIF or video.
- Add a small architecture diagram showing event flow from goal to score to round reset.

## Interview Topics This Project Supports

I can use this project to discuss:

- Why simple projects still benefit from separation of responsibilities.
- How input abstraction makes player/AI control interchangeable.
- How event-driven scoring reduces direct coupling.
- How tunable serialized fields make game feel iteration easier.
- How I would grow a prototype into a more testable production feature.

## Status

Small Unity practice project. Best used as supporting proof beside stronger Unity systems work such as `Team13MGC` or a future content-pipeline/tools demo.
