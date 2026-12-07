# Generative AI Usage Log - GreenUp (Final Stage)

**Tool used:** Claude (Anthropic), via chat.
**Project:** GreenUp, 2D Unity game (Unity 2022.3.62f3).
**Rule followed:** every AI-generated script was reviewed and tested by a human in the Unity Editor.
The AI cannot run Unity, so it never tested anything itself. Results below must be filled in
after testing; nothing is marked as verified until it was.

The full prompts and answers are kept in the chat history; each entry below summarizes them.

---

## Entry 1 - Repository and feedback analysis

- **Prompt (summary):** The teacher's feedback was pasted together with the public repository link. Request: find
  what is wrong in the code and what must be fixed.
- **AI output:** Read the public GitHub repository and reported problems: `GameManager.cs` saved with a wrong text
  encoding (broken accented characters) and Spanish messages; no restart option after victory or defeat; jump
  depending on ground layer and a possibly unassigned `groundCheck`; scripts with few comments; non-descriptive
  commit messages; branches with merge conflicts.
- **Human modification:** Decided to work from `main`, not to merge the conflicting branches, and to fix the game first and the documents after.
- **Verification metric:** The report is correct if each issue can be found in the repository.
  Result: Confirmed when running the project: the player script did not compile in Unity 2022.3 (`linearVelocity`), and the commit history had non-descriptive messages.

## Entry 2 - `GameManager.cs`

- **Prompt (summary):** Fix the end-of-game logic: messages in English, a restart option, documentation comments.
  Keep the existing public API so other scripts do not break.
- **Generated code:** `GameManager.cs` with English victory and defeat messages, restart with the R key or the
  public `RestartGame()` method, XML comments, and reset of the state on scene start.
- **Human modification:** Created a new large centered `StatusText` (TextMeshPro) in the Canvas and assigned it to the GameManager, because the first assignment (`FeedbackText`) was too small to notice. Victory and game-over sounds were already assigned.
- **Verification metric:** (1) Console shows 0 errors after compiling. (2) Reaching 100% sustainability shows the
  victory message. (3) Running out of energy shows the defeat message. (4) R reloads the level in 3 of 3 attempts.
  Result: (1) 0 errors. (2) Victory message shown at 100%. (3) Defeat message shown at 0 energy (after fixing the Status Text). (4) R restarted the level on every attempt tested (3 of 3 checks).

## Entry 3 - `PlayerController.cs` (merged version)

- **Prompt (summary):** Merge the two branch versions of the player script: keep the robust jump of `main` and the
  audio, animations and `SetControlsEnabled` of the other branch. It must compile in Unity 2022.3.
- **Generated code:** Single `PlayerController.cs` using `Rigidbody2D.velocity` (the `main` version used
  `linearVelocity`, which only exists in Unity 6), a ground check with an error message if it is missing,
  jump keys that can be changed in the Inspector, null-safe Animator, footsteps and jump sound.
- **Human modification:** The scene stored Jump Force = 7, which overrode the script default, so the player could not reach the first platform; tuned it in the Inspector until it worked (final value 9). Ground Layer set to "Ground".
- **Verification metric:** (1) 0 Console errors. (2) The player reaches the first platform in 3 of 3 jumps.
  (3) The player cannot move during the introduction and can move afterwards.
  Result: (1) 0 errors after re-adding a file lost during copying. (2) The player reached the first platform after the Jump Force change. (3) The script locks the player's input while the introduction is shown and unlocks it after the last message (checked in code and in play).

## Entry 4 - `IntroductionManager.cs`

- **Prompt (summary):** Make the introduction work with the merged player script and translate the text to English.
- **Generated code:** Introduction texts in English, calls to `SetControlsEnabled`, safe handling of the button
  text, removal of the button listener on destroy. Serialized field names were kept so the scene references stay valid.
- **Human modification:** Translated the leftover Spanish texts that are stored in the scene (title, button) and removed a stray "¡". Added a static flag so the introduction is skipped after restarting with R.
- **Verification metric:** The four messages appear in order and the player is released after the last one.
  Result: Messages appeared in English in the published build; after R the level restarts without the introduction.

## Entry 5 - `CameraFollow.cs`

- **Prompt (summary):** The camera does not move and the play area feels tiny. Add a camera that follows the player.
- **Generated code:** `CameraFollow.cs`, a smooth 2D follow using `LateUpdate` with a configurable offset.
- **Human modification:** Set Target to the player's child object, then made the camera keep a fixed height (the jump moved it into empty background). Camera Size 5.4 and a sky-colored background. At first Min X and Max X were both 0 because the level was small; after the level was extended (Entry 6) they became Min X 0 and Max X 39.5. Invisible wall colliders were added so the player cannot leave the level (first attempt failed because the Offset field was edited instead of Size).
- **Verification metric:** The player stays on screen during the whole level without jitter. Result: Player stays on screen after the changes; no jitter observed in the build.


## Entry 6 - Longer level, objectives and moving platforms

- **Prompt (summary):** The level was too short (about 18 units, one screen). Asked how to make it longer while keeping the
  three objectives (bins, pipe, tree) and how to stop two moving platforms from overlapping.
- **AI output:** Step-by-step Inspector instructions (no new script): duplicate the ground and sky tiles to reach about 58 units,
  move the wall collider to X 48.27, set the camera Max X, give each `MovingPlatform` its own Point A / Point B pair,
  and keep the objectives spread over the three sections.
- **Human modification:** Duplicated the tiles with Flip X on the middle ones, added a fourth tile when a blue strip showed at the
  end, fixed Max X (38.27 first, then 39.5 because the web canvas is 16:10 and shows less width), reset an accidental rotation and
  corrected a wrong Point A reference.
- **Verification metric:** The player can walk from the start to the right wall, the camera never shows the empty area, and the
  platforms do not touch each other. Result: The player reached the end of the level in the browser build; the camera and sky
  fit after the fixes; the three moving platforms moved on separate routes.

## Entry 7 - Collisions found while testing (spikes and static platforms)

- **Prompt (summary):** "The spikes do nothing" and "the player should be able to stand on Platform01 as the teacher asked".
- **AI output:** Explained that damage is blocked after victory (`gameEnded` in `GameManager`), so the test was invalid; then
  found from the Inspector screenshot that `Platform01` had no collider.
- **Human modification:** Tested the spikes again in a fresh Play session and added a `BoxCollider2D` (4.19 x 1.11) on the
  Ground layer to `Platform01` and `Platform01 (1)`.
- **Verification metric:** Each spike removes one energy point; the player lands on both static platforms.
  Result: Spikes damaged the player in the fresh session; the saved scene contains the colliders on both platforms.

## Entry 8 - Screen reader support (WCAG 2.2 / UDL)

- **Prompt (summary):** Add screen reader support to a Unity WebGL game, because the canvas is not readable by assistive technology.
- **Generated code:** `ScreenReaderAnnouncer.cs` (static class), `ScreenReaderBridge.jslib` (writes messages into a hidden
  ARIA live region), calls to `Announce` in `GameManager`, `PlayerInteraction` and `IntroductionManager`, and Enter / Space
  to advance the introduction. The exported `index.html` was patched after the build (page title, `main`, hidden heading,
  `role="log"` region, labeled canvas).
- **Human modification:** Built the WebGL version, checked that the messages are written in the Unity Console in the Editor
  (`[ScreenReader] ...`) and in the published page.
- **Verification metric:** (1) 0 Console errors. (2) Each event (intro, sort, repair, plant, damage, victory, defeat) writes one
  message. Result: (1) 0 errors. (2) The `[ScreenReader]` lines appeared in the Console during Play. Not yet verified with a real
  screen reader (NVDA); see the technical report.

## Entry 9 - Color contrast of the feedback messages

- **Prompt (summary):** The teacher said accessibility in the interface is not evidenced. Asked for a measurable check of the
  message colors against WCAG 2.2 (minimum 4.5:1 for normal text).
- **AI output:** Calculated contrast with the WCAG relative luminance formula from the sampled colors of the sky (41,193,255) and
  the dark hill (121,163,178). Several old colors failed (for example organic 2.5:1 and 1.9:1). Proposed darker colors.
- **Human modification:** Applied the new colors in `PlayerInteraction.cs` and `GameManager.cs` and confirmed the text is readable
  in the game.
- **Verification metric:** Every message color reaches at least 4.5:1 on both backgrounds.
  Result: All six colors reach 4.6:1 or more (organic 6.1 / 4.6, pipe 6.7 / 5.1, error 6.1 / 4.6, victory 6.1 / 4.6, defeat 6.1 / 4.6,
  recyclable 8.1 / 6.1). The values come from the formula, not from an automatic tool.

## Entry 10 - Asset names in English

- **Prompt (summary):** The teacher asked for game information in English. Asked which asset and folder names were in Spanish or had typos.
- **AI output:** Listed the names to change (bins, audio files and typos such as `BuilgingTall02`) and the bin colors required by
  Resolution 2184 of 2019 (white, black and green).
- **Human modification:** Renamed the files in Unity (so references stay valid), deleted four unused bins (yellow, brown, blue and
  green with the wrong colors) and an empty Spanish-named folder.
- **Verification metric:** No Spanish names remain and the game still runs. Result: The game ran with sounds and bins after the renaming.

---

## Entry 11 - Waste pickups, bins and scoring (`WastePickup.cs`, `WasteSpawner.cs`, `WasteBin.cs`, `PlayerInteraction.cs`)

- **Prompt (summary):** The teacher said the core mechanics and the social goal were weak. Asked for waste lying on the street that the
  player picks up, carries and puts in the correct bin (white for recyclable, green for organic), with points and feedback.
- **AI output:** A spawner that places 6 waste items on the ground, a pickup component, a carried-item icon above the player,
  bin logic with +10 points for a correct bin and -5 for a wrong one, and a Q key to drop the carried item.
- **Human modification:** Reset the spawner in the Inspector, tested every item and bin, and fixed what failed (an item that could not be
  dropped, which led to the Q key).
- **Verification metric:** All 6 items can be picked up, sorted and counted. Result: the sustainability meter reached 60% only after all 6 were sorted.

## Entry 12 - Pipe repair order, tree watering and living scenery (`PipeRepair.cs`, `TreePlanting.cs`, `LevelDecorator.cs`)

- **Prompt (summary):** Asked to use unused art to make the repair and the tree more than one key press: a repair with ordered steps and a tree that must be planted and watered.
- **AI output:** A pipe repair in three ordered steps (close valve, patch, open valve with keys 1, 2, 3; a wrong order resets), a sapling that
  must be planted and then watered from a water tap, and a decorator that swaps dead trees and flowers for living ones as the meter rises.
- **Human modification:** Tested the order, moved a house that hid the spikes (X = 11.6) and checked the water tap position.
- **Verification metric:** The level can be won only by doing all steps. Result: a full playthrough ended in victory at 100% (60 waste + 20 pipe + 20 tree).

## Entry 13 - Points, timer and difficulty (`GameManager.cs`)

- **Prompt (summary):** Asked for a visible score and more difficulty, without excluding players who need more time (WCAG 2.2.1).
- **AI output:** A points label, a 3-minute countdown that starts when the introduction ends, a "Time is up!" defeat, a victory bonus,
  and a T key that turns the timer off or on.
- **Human modification:** Moved the labels so they do not overlap the sustainability bar and tested the timer and the T key.
- **Verification metric:** Timer ends the level at 0 and can be turned off. Result: tested in play.

## Entry 14 - Tooling problem found while working

- **Prompt (summary):** Some files copied from the AI workspace to the project had old content.
- **AI output:** Wrote the file, waited, then compared file sizes and searched for key lines before using it.
- **Human modification:** Re-checked in Unity that the compile had no errors.
- **Verification metric:** Sizes and key lines match after copying.

---

## Limits and honesty notes

- The AI could not open or run Unity, so all behavior had to be tested by the student.
- Scripts not listed here were not changed with AI help in this stage.
- Art, sound and animation assets were made in an earlier stage and are not part of this stage's work.
