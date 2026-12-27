# Asset provenance

All game art and effects in this repository were created specifically for Ludo Combat. No third-party game source, proprietary Ludo Star assets, downloaded character packs or music recordings are included.

| Asset | Source | Editing |
| --- | --- | --- |
| Knight character | Original geometry generated in Blender | `ArtSource/LudoCombat.blend` or `Tools/create_assets.py` |
| Sword and dagger | Original pointed blade meshes and handles | Same Blender source |
| Blaster | Original stylized energy weapon model | Same Blender source |
| Hammer | Original mallet model | Same Blender source |
| Board tiles | Original beveled ceramic mesh | Same Blender source |
| Board, pads and arena | Original Unity primitive composition and generated star mesh | `BoardView.cs`, `CombatDirector.cs` |
| Panel graphics | Original rounded panel texture generated at runtime | `GameHud.cs` |
| Hop, roll, impact, blaster and home sounds | Original procedural non-musical effects | End of `Tools/create_assets.py` |
| UI font | Unity's built-in `LegacyRuntime.ttf` | Supplied by Unity; not separately redistributed here |

Unity packages and the Unity runtime remain subject to Unity's own licenses. Blender is used as an authoring tool; the exported models do not require Blender to run.

The character uses separate rigid body-part pivots rather than a humanoid skeletal rig. Combat animation is procedural and can be replaced with Animator clips later without changing the rules engine.
