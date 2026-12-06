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
  Result: (1) 0 errors after re-adding a file lost during copying. (2) The player reached the first platform after the Jump Force change. (3) Introduction lock: [verify in the build and write the result].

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
- **Human modification:** Set Target to the player's child object, then made the camera keep a fixed height (the jump moved it into empty background). Camera Size 5.4 and a sky-colored background. Because the level is small, Min X and Max X were both set to 0. Invisible wall colliders were added so the player cannot leave the level (first attempt failed because the Offset field was edited instead of Size).
- **Verification metric:** The player stays on screen during the whole level without jitter. Result: Player stays on screen after the changes; no jitter observed in the build.

---

## Limits and honesty notes

- The AI could not open or run Unity, so all behavior had to be tested by the student.
- Scripts not listed here were not changed with AI help in this stage.
- Art, sound and animation assets were made in an earlier stage and are not part of this stage's work.
