# Rollfall

> Keep rolling. The road is falling behind you.

**Rollfall** is a 3D endless runner made with Unity 6. Steer a glowing ball along a randomly generated, color-shifting path, collect coins and go as far as you can before you fall.

![Rollfall gameplay: the ball reaches 200 m on a pink path](docs/images/milestone.png)

## Video

**[Watch the gameplay video on YouTube](https://youtu.be/slVXtacv4Kg)**

## Screenshots

| Countdown | Collecting coins |
|---|---|
| ![Countdown before the run starts](docs/images/countdown.png) | ![The ball next to two coins](docs/images/coins.png) |
| **Speed lines** | **Pause** |
| ![Speed lines at 319 m](docs/images/speed.png) | ![Pause screen](docs/images/pause.png) |

![Game over screen with the final score](docs/images/game-over.png)

## Features

- **Endless path:** platforms are generated ahead of the ball, with random turns.
- **Falling platforms:** each one turns red, shakes and drops once you have passed it.
- **Rising speed:** the ball never stops accelerating.
- **Coins:** each coin adds 10 points.
- **Countdown and pause:** a 3-second countdown starts each run, and you can pause at any time before you fall.
- **Saved record:** your best score is kept between sessions.
- **Game feel:** particles, speed lines, screen flashes, camera shake, slow motion and a celebration every 100 m.
- **Generated audio:** all sound effects and music are created in code, with no audio files.

## Controls

| Key | Action |
|---|---|
| `A` / `Left arrow` | Move left |
| `D` / `Right arrow` | Move right |
| `P` / `Esc` | Pause or resume |
| `R` | Retry after falling |

## Scoring

**Total score = meters travelled + coin points**

## Run the project

1. Clone or download this repository.
2. In Unity Hub, add the project folder and open it with **Unity 6.3 LTS (6000.3.30f1)**.
3. Open `Assets/Scenes/SampleScene.unity`.
4. Press **Play**.

The first time you open the project, an editor script builds the scene automatically. To rebuild it later, use **BolaInfinita > Construir escena** in the Unity menu. Rebuilding replaces the main game objects in the scene.

## Scripts

The code and in-game text are in Spanish.

| Script | Purpose |
|---|---|
| `Bola.cs` | Ball movement and acceleration |
| `GeneradorPlataformas.cs` | Path, coin placement and platform colors |
| `Plataforma.cs` | Platforms rising, shaking and falling |
| `Moneda.cs` | Coin animation and collection |
| `GestorJuego.cs` | Countdown, pause, score, record and game over |
| `CamaraSigue.cs` | Follow camera, field of view and shake |
| `Efectos.cs` | Particles, floating text and screen flashes |
| `LineasVelocidad.cs` | Speed lines |
| `TextoFlotante.cs` | Floating text animation |
| `Sonidos.cs` | Generated sound effects and music |
| `ConstruirBolaInfinita.cs` | Editor tool that builds the scene |

## Built with

- Unity 6.3 LTS and C#
- Universal Render Pipeline
- Unity Input System
- TextMesh Pro

## About

Created as a prototype for the master's course *Interacción y Experiencia del Usuario* (User Interaction and Experience). The original project name is **Bola Infinita**.
