# Bounce to the Hoop

A 2D physics platformer where you play as a basketball. Drag to aim, release to launch, and bounce your way through each level into the hoop.

Originally made in a few hours for [Trijam #262](https://itch.io/jam/trijam-262), later revived and upgraded to Unity 6.

## How to Play

| Action | Mouse / Keyboard | Touch | Gamepad |
|---|---|---|---|
| Aim & launch | Click, drag back, release | Touch, drag back, release | — |
| Pause | `Esc` | — | `Start` |
| Restart level | `R` | — | `Select` |

Pull back like a slingshot: the further you drag, the stronger the throw (up to a limit). A dotted line shows where the ball will fly. You get one extra throw in mid-air, refilled when you land.

## Mechanics

- **Hoop:** drop the ball through it from above to finish the level.
- **Spikes and enemies:** touching them is game over. Enemies patrol a fixed route and can't be defeated.
- **Portals:** teleport the ball to a linked portal.
- **Bounce pads:** launch the ball and give the mid-air throw back.
- **Brick blocks:** a hard hit breaks them and the ball bounces back.
- **Glass blocks:** a fast ball smashes through, a slow one bounces off.
- **Sticky walls:** catch the ball so you can throw again from there.
- **Moving platforms:** carry the ball back and forth.
- **Sticky ball:** the ball turns green and sticks to every surface.
- **Sticky portals:** a green one makes the ball sticky, an orange one turns it back.

The game has 15 levels, plus a main menu and an end screen.

## Tech

- **Unity** 6000.6.6f1
- **URP** with the 2D Renderer, 2D lights and Pixel Perfect Camera
- **Cinemachine 3** for the follow camera
- **DOTween** for tweens
- **Input System** with project-wide actions (`Gameplay`: Throw, Point, Pause, Retry)
- **TextMesh Pro** (bundled with uGUI)

## Getting Started

1. Clone the repository:
   ```
   git clone https://github.com/abdullahgedik/bounce-to-hoop.git
   ```
2. Open the folder with Unity **6000.6.6f1** (via Unity Hub).
3. Open `Assets/_Game/Scenes/Level_00.unity` (main menu) and press Play.

## Project Structure

```
Assets/
├── _Game/
│   ├── Animations/
│   ├── Audios/        # Music and sound effects
│   ├── Editor/        # Level switcher window
│   ├── Materials/     # 2D physics materials
│   ├── Prefabs/       # Core, Level, UI
│   ├── Scenes/        # Level_00 (menu) … Level_16 (end screen), Level_Test
│   ├── Scripts/       # Ball, Core, Effects, Level, UI
│   ├── Sprites/
│   └── Tilemaps/      # Brick rule tile, decor tiles and palette
├── DOTween/
├── InputActions/      # Project-wide input actions
└── Renderer/          # URP assets
```

## Level Design

Drag prefabs from `Prefabs/Level` into a scene. Switch between levels with **Tools → Bounce to the Hoop → Level Switcher**.

## History

The original jam version (Unity 2022.3) is preserved under the [`trijam-original`](https://github.com/abdullahgedik/bounce-to-hoop/tree/trijam-original) tag.
