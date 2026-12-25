<div align="center">

<img src="docs/images/logo.png" alt="Rollfall logo" width="150">

# Rollfall

<img src="docs/images/banner.png" alt="Rollfall, a 3D endless runner. Keep rolling. The road is falling." width="100%">

<br><br>

[![Unity](https://img.shields.io/badge/Unity-6.3_LTS-000000?style=for-the-badge&logo=unity&logoColor=white)](https://unity.com)
![C#](https://img.shields.io/badge/C%23-Scripts-9682F5?style=for-the-badge)
![URP](https://img.shields.io/badge/Render-URP-78CDF0?style=for-the-badge)
![Status](https://img.shields.io/badge/Status-Playable_prototype-FF5FAA?style=for-the-badge)

### Steer the ball. Grab the coins. Don't look back.

The path is random, the speed keeps rising,<br>and every platform you leave behind falls into the void.

**[🎬 Video](#-video)** &nbsp;·&nbsp; **[✨ Features](#-features)** &nbsp;·&nbsp; **[🎮 Controls](#-controls)** &nbsp;·&nbsp; **[🚀 Run it](#-run-the-project)** &nbsp;·&nbsp; **[🧩 Code](#-inside-the-code)**

<br>

<img src="docs/images/gameplay.gif" alt="Gameplay: the ball rolls along a pink path, collecting coins" width="80%">

</div>

---

## 🎬 Video

<div align="center">

<a href="https://youtu.be/slVXtacv4Kg"><img src="docs/images/video-cover.png" alt="Watch the Rollfall video on YouTube" width="80%"></a>

**[Watch it on YouTube](https://youtu.be/slVXtacv4Kg)**

</div>

## ✨ Features

| | |
|---|---|
| 🛣️ **Endless random path** | Platforms rise from the dark ahead of you, with a new route every run |
| 🔴 **Falling platforms** | Each one turns red, shakes and drops once you have passed it |
| ⚡ **Rising speed** | The ball never stops accelerating, and the camera view widens with it |
| 🌈 **Shifting colors** | The path slowly moves through the whole color wheel |
| 🪙 **Coins** | 10 points each, with sparks and a flash |
| 🎉 **Milestones** | A celebration every 100 m |
| 🏆 **Saved record** | Your best score is kept between sessions |
| 🎵 **Audio made in code** | All music and sound effects are generated, with no audio files |

## 📸 Screenshots

<table>
  <tr>
    <td width="50%"><img src="docs/images/countdown.png" alt="Countdown before the run starts"><br><p align="center"><b>3, 2, 1...</b></p></td>
    <td width="50%"><img src="docs/images/milestone.png" alt="Celebration at 200 m"><br><p align="center"><b>Every 100 m counts</b></p></td>
  </tr>
  <tr>
    <td width="50%"><img src="docs/images/speed.png" alt="Speed lines at 319 m"><br><p align="center"><b>Faster and faster</b></p></td>
    <td width="50%"><img src="docs/images/game-over.png" alt="Game over screen with the final score"><br><p align="center"><b>One more try?</b></p></td>
  </tr>
</table>

## 🎮 Controls

| Key | Action |
|:---:|---|
| <kbd>A</kbd> or <kbd>←</kbd> | Move left |
| <kbd>D</kbd> or <kbd>→</kbd> | Move right |
| <kbd>P</kbd> or <kbd>Esc</kbd> | Pause or resume |
| <kbd>R</kbd> | Retry after falling |

> **Score = meters travelled + coin points**

## 🔄 How a run works

```mermaid
flowchart LR
    A([Countdown]) --> B[Roll and steer]
    B --> C[Collect coins]
    C --> B
    B <--> D[Pause]
    B --> E[Fall]
    E --> F([Score and record])
    F -->|Press R| A
```

## 🚀 Run the project

1. Clone the repository:
   ```bash
   git clone https://github.com/AnassLAMAALAM/rollfall.git
   ```
2. Add the folder in Unity Hub and open it with **Unity 6.3 LTS (6000.3.30f1)**.
3. Open `Assets/Scenes/SampleScene.unity`.
4. Press **Play**.

The first time you open the project, an editor script builds the scene automatically. To rebuild it later, use **BolaInfinita > Construir escena** in the Unity menu. Rebuilding replaces the main game objects in the scene.

## 🧩 Inside the code

The code and in-game text are in Spanish.

<details>
<summary><b>See what each script does</b></summary>

<br>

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

</details>

### 📁 Project structure

```text
rollfall/
├── Assets/
│   ├── Editor/        Scene builder
│   ├── Materiales/    Ball, coin, platform and particle materials
│   ├── Prefabs/       Coin and platform
│   ├── Scenes/        SampleScene
│   └── Scripts/       Game code
├── Packages/          Unity packages
├── ProjectSettings/   Unity settings
└── docs/images/       README images
```

### 🎛️ Make it your own

Change these values in the Unity Inspector:

| Setting | Script | Value | What it changes |
|---|---|:---:|---|
| `velocidadAvance` | `Bola` | 8 | Starting speed, in m/s |
| `aceleracion` | `Bola` | 0.2 | Speed gained every second |
| `velocidadLateral` | `Bola` | 6 | Sideways speed, in m/s |
| `probMoneda` | `GeneradorPlataformas` | 0.35 | Chance of a coin on each platform |
| `paso` | `GeneradorPlataformas` | 1.5 | How sharply the path turns |
| `segundosCuentaAtras` | `GestorJuego` | 3 | Countdown length, in seconds |

**Built with** Unity 6.3 LTS, C#, Universal Render Pipeline, Unity Input System and TextMesh Pro.

## 🎓 About

Created by [Anass Lamaalam](https://github.com/AnassLAMAALAM) as a prototype for the master's course *Interacción y Experiencia del Usuario* (User Interaction and Experience). The original project name is **Bola Infinita**.

<div align="center">
<br>

<img src="docs/images/logo.png" alt="" width="56">

**How far can you roll?**

</div>
