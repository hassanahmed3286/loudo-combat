# Design and implementation

The core loop preserves Ludo: roll, select a legal pawn, move, resolve capture/home, grant a bonus or advance the player. Combat is a cosmetic celebration of a confirmed capture, so the board's rules remain predictable.

`LudoRules` owns legal actions, turn state, captures and victory. `GameController` serializes presentation through coroutines. While a move resolves, further rolls and pawn selections are rejected. A human capture prompts for a weapon before committing the move. Bots choose their own weapon. Skipping a cinematic accelerates its timeline and does not bypass rules resolution.

`BoardView` maps each player's relative progress onto a shared 52-cell track. Protected squares never capture; paired rivals on unsafe squares block both transit and landing. Finished pawns stay visible near the center.

`CombatDirector` stages the two characters on a separate arena in the same scene, moves the camera there, performs the selected finisher, returns the camera, then lets the controller send the victim back to base. Impact uses a stylized launch and confetti without wounds or gore.

## Visual direction

Midnight navy table, champagne metal trim, ceramic pathways, and four saturated kingdom colors. Knights use rounded helmets, bright visors and oversized toy weapons. The interface keeps the board left and the current player's command panel right. It scales inside a centered 1600 × 1000 design area.

## Next extensions

- Save/restore complete rule state and random source for interrupted matches.
- A configurable rule set for regional variants and 2-player matches.
- Network authority, reconnects and lobby flow for online multiplayer.
- Mobile layout and touch target testing before Android/iOS builds.
- More detailed character rigging, animation clips and finishing moves.

None of these future extensions is needed to play the local four-player prototype.
