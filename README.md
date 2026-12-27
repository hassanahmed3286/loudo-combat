# Ludo Combat

A Unity Ludo game where every capture becomes a short, playful 3D battle. Four tiny armored knights race home for each kingdom. The capturing player chooses a sword, dagger, blaster, or hammer; the captured pawn returns to base after the animation.

![Ludo Combat board](Documentation/Screenshots/board.png)

![Original Blender models](Documentation/Screenshots/assets.png)

## Play

Open this folder in **Unity 6000.7.1f1 (Unity 6.7 LTS)**. Open `Assets/Scenes/Arena.unity` and press Play. If the scene has not been generated, choose **Ludo Combat → Set up project** first.

- **Play Solo:** you control Crimson; Jade, Amber and Azure are tactical bots.
- **Pass & Play:** four people take turns on the same device.
- **Preview a Capture / Combat Demo:** sets up a legal capture immediately so you can try all four weapons. This starts a fresh demo match.
- Click **Roll the Dice** (or press Space), then click a glowing pawn. Keys **1–4** also select your pawns.
- Choose a weapon when a capture is available. **Skip Animation** speeds through the cinematic without changing its outcome.
- Sound effects can be muted from the header. There is no background music.

The Windows build, when generated, is at `Builds/Windows/Ludo Combat.exe`. Keep its adjacent data folder and DLLs with the executable. Build outputs are intentionally excluded from Git.

## Included

- Complete four-player local Ludo rules and win state.
- Solo bots that prioritize home, captures, deployment and safety.
- Animated movement, dice rolling, stacked pawns and selectable move highlights.
- Four weapon-specific capture cinematics with camera transitions, confetti, knockback and sound effects; no gore.
- Original Blender knight, weapon and board-tile models, plus editable `.blend` source.
- Landscape desktop interface, in-game rules, new-match selection and a combat demo.
- Engine-independent rules and a seeded simulation test suite.

This is a playable **local prototype**. Online matchmaking, accounts, Android/iOS builds, persistent match saves and monetization are not implemented. Closing the application ends the current match. Weapon choice changes the animation, not capture probability; standard Ludo outcomes remain deterministic after the dice roll.

## Rules used here

Ludo has regional variations. This project uses the following explicit rules:

1. A six deploys a pawn onto its starting square; deployment consumes the roll.
2. Pawns travel clockwise around the 52-square track, then enter their own home lane. `Progress = -1` is base, `0..50` is the shared track, `51..55` is the home lane, and `56` is finished.
3. Four starts and four star squares are safe. Pawns of different colors may share safe squares.
4. Landing on a single rival on an unsafe square captures it. Two same-color pawns on an unsafe square form a blockade: opponents cannot pass or land there. Your own pawns can pass your blockade.
5. A six, capture or exact arrival home grants another roll. Three consecutive sixes forfeit the **third roll**; the earlier moves remain. If no legal move exists, the turn passes, including on a six.
6. Exact rolls are required to finish. The first player to finish all four pawns wins.

## Development

Run the engine-independent tests with PowerShell 7:

```powershell
pwsh -NoProfile -File Tools/test-rules.ps1
```

Tests cover deployment, safe cells, track wrapping, blockades, capture bonuses, home entry, exact finishes, invalid actions, three sixes and victory, followed by 500 seeded complete bot matches.

Build Windows from Unity's **Ludo Combat → Build Windows game** menu, or close the Editor and run:

```powershell
pwsh -File Tools/build-windows.ps1
```

Run all four capture cinematics automatically in a built player:

```powershell
& '.\Builds\Windows\Ludo Combat.exe' --smoke-test -logFile "$PWD\Logs\smoke.log"
```

Successful execution logs `SMOKE PASS` for each weapon and `SMOKE TEST COMPLETE`.

Regenerate the original assets:

```powershell
& 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe' --background --python Tools/create_assets.py
```

## Structure

| Location | Purpose |
| --- | --- |
| `Assets/Scripts/Core` | Rules and bot decisions; no Unity dependency |
| `Assets/Scripts/Runtime` | Board, interface, input and combat presentation |
| `Assets/Resources/Models` | Exported original FBX assets |
| `Assets/Resources/Audio` | Original synthesized sound effects |
| `Assets/Editor` | Scene setup, import settings and Windows build command |
| `ArtSource/LudoCombat.blend` | Editable source models |
| `Tools/create_assets.py` | Reproducible Blender asset creation |
| `Tests` | Rules regression and simulation tests |

See [asset provenance](Documentation/ASSETS.md) and [design notes](Documentation/DESIGN.md).
