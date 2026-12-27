# Verification

Validated on Windows with Unity 6000.7.1f1.

- Rules suite: **500 complete seeded bot matches**, 181,211 turns, and 7,232,843 assertions passed. The suite also covers exact finishes, protected cells, blockade transit and landing, bonus turns, invalid moves and three consecutive sixes.
- Windows standalone build completed successfully with no C# compilation errors.
- Unity project verification passed with no missing/orphaned metadata, duplicate GUIDs, conflict markers or invalid package declarations.
- Runtime smoke test completed all four capture animations (Sword, Dagger, Blaster, Hammer), verifying that the target returned to base and the attacker retained the turn.
- Start-menu and weapon-panel visibility are checked in the runtime smoke test.
- Interactive Windows playtest checked the solo menu, dice button, automatic bot turns, capture weapon selection, capture return state, pass-and-play selection and rules overlay.
- Actual player screenshots are in `Documentation/Screenshots`. `assets.png` is a Blender render of the source models; the other images are from the Unity player.

The local prototype does not include online multiplayer, mobile builds or persistent match saves. These checks do not constitute testing on mobile devices or other operating systems.
