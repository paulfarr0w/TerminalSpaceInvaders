# 👾 Terminal Space Invaders

A fully-featured, arcade-faithful Space Invaders clone that runs entirely in your terminal — written in C# using only the .NET standard library. No dependencies, no NuGet packages, no windowing toolkit. Just raw console output and a tight game loop.

```
 SCORE: 0240   HI-SCORE: 1000      WAVE: 01      LIVES: ♥ ♥ ♥
════════════════════════════════════════════════════════════════════════════════
  .       *          .              .        *           .         .
      [O] [O] [O] [O] [O] [O] [O] [O]            .               *
      <H> <H> <H> <H> <H> <H> <H> <H>       .
      /V\ /V\ /V\ /V\ /V\ /V\ /V\ /V\                    .         *

                    ██████████████████████
                    ██████████████████████
                    ████          ████
                                                  ^
  .          *                            .      _/=\_          *
════════════════════════════════════════════════════════════════════════════════
```

---

## Features

| Feature | Detail |
|---|---|
| **Flicker-free rendering** | Double-buffered off-screen grid — entire 80×24 frame compiled into a single `Console.Write` per tick |
| **30 FPS game loop** | `Stopwatch`-based frame timer with `Thread.Sleep` to cap at ~33 ms/frame |
| **Alien fleet** | 3 rows × 8 columns; lateral sweep + descend-on-boundary movement |
| **Dynamic fleet speed** | Movement delay scales from 15 frames (full fleet) down to 1 frame (last invader) |
| **Alien firing** | Random shooter selected from the lowest-alive alien in each column |
| **Player laser** | Single shot on-screen at a time, classic arcade style |
| **Laser vs laser** | Opposing lasers cancel each other on contact |
| **Destructible bunkers** | 4 archway-shaped bunkers with 3 health stages (█ → ▓ → ▒) |
| **Player invulnerability** | Ship blinks for ~1.5 s after being hit |
| **Wave progression** | Fleet respawns on a new wave after every clear; alien fire rate increases |
| **ANSI colour** | Magenta / Yellow / Cyan rows, Green player & bunkers, Red player laser, Magenta alien laser |
| **Twinkling star background** | 20 randomly placed stars that twinkle each frame |
| **HUD** | Live score, hi-score, wave number, and remaining lives (♥) |
| **Overlays** | Start screen with score table, Game Over screen, Victory screen |
| **Terminal cleanup** | `Ctrl+C` handler restores cursor visibility and terminal colour |

---

## Controls

| Key | Action |
|---|---|
| `←` / `A` | Move left |
| `→` / `D` | Move right |
| `Space` | Fire laser |
| `Esc` | Pause / return to start screen |
| `Space` / `Enter` | Start game / restart after game over |
| `Esc` (on start/end screen) | Quit |

---

## Scoring

| Alien | Points |
|---|---|
| `[O]` Top row | 30 pts |
| `<H>` Middle row | 20 pts |
| `/V\` Bottom row | 10 pts |

---

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download) or later
- A terminal that supports **ANSI escape codes** (macOS Terminal, iTerm2, Windows Terminal, most Linux terminals)
- Minimum **80 columns × 24 rows** terminal window

> **Note:** The game sets its own window size automatically on Windows. On macOS/Linux, resize your terminal to at least 80×24 before launching for the best experience.

---

## Running the Game

### Option 1 — `dotnet run` (recommended for development)

```bash
git clone https://github.com/paulfarr0w/TerminalSpaceInvaders.git
cd TerminalSpaceInvaders
dotnet run
```

### Option 2 — Build a self-contained binary

```bash
# macOS (Apple Silicon)
dotnet publish -c Release -r osx-arm64 --self-contained true -o ./dist

# macOS (Intel)
dotnet publish -c Release -r osx-x64 --self-contained true -o ./dist

# Linux x64
dotnet publish -c Release -r linux-x64 --self-contained true -o ./dist

# Windows x64
dotnet publish -c Release -r win-x64 --self-contained true -o ./dist
```

Then run the produced binary directly from `./dist/`.

---

## Project Structure

```
TerminalSpaceInvaders/
├── Program.cs          # Shared state fields, FrameCell buffer, Main game loop
├── GameSetup.cs        # InitializeStars, ResetGame, InitializeBunkers
├── GameInput.cs        # ProcessInput — non-blocking Console.KeyAvailable handler
├── GamePhysics.cs      # UpdateGamePhysics — movement, collisions, alien AI
├── GameRenderer.cs     # DrawFrame, DrawGameplay, ANSI helpers, screen overlays
├── Models/
│   ├── Alien.cs        # Alien entity (position, sprite, score value, alive state)
│   ├── BackgroundStar.cs
│   ├── BunkerCell.cs   # Individual bunker segment with health
│   └── Laser.cs        # Projectile (player or alien) with direction
└── TerminalSpaceInvaders.csproj
```

All game-logic files use `partial class Program` so they share state without any additional plumbing.

---

## Architecture Notes

### Double-Buffered Rendering
Every frame, a `FrameCell[80, 24]` back-buffer is populated with characters and `ConsoleColor` values. Before writing to the terminal, all cells are serialised into a single `StringBuilder` using ANSI SGR colour-change codes only when the colour actually changes (minimising escape-sequence overhead). The entire string is then emitted in one `Console.Write` call — eliminating the cursor-flicker that plagues naive line-by-line console games.

### Game Loop
```
Stopwatch.Restart()
  → ProcessInput()      non-blocking key drain
  → UpdateGamePhysics() entity movement + collision sweeps
  → DrawFrame()         back-buffer → single Console.Write
Thread.Sleep(remaining ms to hit 33ms target)
```

### Alien Speed Scaling
```csharp
int moveSpeedDelay = Math.Max(1, (int)(15 * ((double)aliveCount / totalCount)));
```
When the full 24-alien fleet is alive the delay is 15 frames (~0.5 s per step). As the fleet thins the delay approaches 1 frame (~33 ms), recreating the iconic arcade speed-up.

---

## License

MIT — do whatever you like with it.
