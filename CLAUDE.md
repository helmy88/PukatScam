# Pukat Scam

A 2D portrait mobile game about spotting phishing, written in **Bahasa Malaysia** for university students. Built by helmy88.

## Concept

The player is **Pak Mat**, fishing at a kampung jetty. Each catch reeled in is a message: an **SMS**, a **WhatsApp** message or an **e-mel**. For each one, the player decides whether it is a scam or genuine before the tide goes out.

## Rules

| Rule | Detail |
|---|---|
| Swipe **left** = **Lepas** | "Release": the player judges the message a **scam**. |
| Swipe **right** = **Simpan** | "Keep": the player judges the message **genuine**. |
| **Air surut** | The tide timer for each catch. **If it runs out, it counts as a wrong answer.** |
| **Mod Kanta** | Lens mode. Highlights **up to 3 red flags** in a scam message, each with a short explanation. **2 uses per Hari.** |
| **Hari** | A day = **10 catches**. |
| **Umpan** | Bait. The player starts each Hari with **3 Umpan**. Each wrong answer (including a timeout) costs **1 Umpan**. At 0 Umpan, the day is over. |
| **Mata** | Points. **+10** for each correct answer. |

Not decided yet: how long the Air surut timer is, whether a wrong answer also loses points, and whether unused Mod Kanta uses or Umpan carry over between days. Ask before you assume any of these.

## Glossary (BM → code naming)

Use the English name in code and the BM term in player-facing text.

| BM (UI) | Meaning | Code name |
|---|---|---|
| Lepas | Release → mark as scam | `Verdict.Scam` / `SwipeLeft` |
| Simpan | Keep → mark as genuine | `Verdict.Genuine` / `SwipeRight` |
| Air surut | Tide going out (the timer) | `TideTimer` |
| Mod Kanta | Lens mode (red-flag reveal) | `LensMode` |
| Hari | Day (one round of 10 catches) | `Day` |
| Umpan | Bait (lives) | `Bait` |
| Mata | Points (score) | `Score` |
| Tangkapan | Catch (one message) | `Catch` / `Message` |
| Tanda merah | Red flag | `RedFlag` |
| e-mel / SMS / WhatsApp | Message channel | `MessageChannel` |

## Tech stack

- **Engine:** Unity 6.6 (`6000.6.x`, see `ProjectSettings/ProjectVersion.txt`)
- **Language:** C#
- **Rendering:** URP 2D (Universal Render Pipeline with the 2D Renderer)
- **UI:** uGUI (Canvas), **not** UI Toolkit, for in-game UI
  - Canvas Scaler: *Scale With Screen Size*, reference resolution **1080 × 2340**, portrait
- **Input:** Input System package (`com.unity.inputsystem`). Swipes go through it, not the legacy `Input` class.
- **Platform:** Android, **portrait only**
- **Player Settings:** Company `USAS`, Product `Pukat Scam`, Android id `com.USAS.PukatScam`, version `0.1` (code 1), minimum API 26, IL2CPP, ARM64 only, portrait only. `AndroidBuild.cs` owns these: **Pukat Scam → Android → Configure Build Settings** applies them, **Build APK** also builds `Builds/PukatScam.apk` (git-ignored). Change the version in `AndroidBuild.Version`, then rebuild the scenes (Splash and Tetapan show it).
- **App icon:** `Assets/Art/Icon/AppIcon.png`, composed from the Splash sprites by **Pukat Scam → Android → Rebuild App Icon** (Pak Mat's group is scaled into the middle two-thirds that launchers keep). It is the default icon and the background of the Android adaptive icon; the foreground layer is empty.

## Conventions

- **All player-facing text is in Bahasa Malaysia**: UI labels, message content, red-flag explanations, tutorials. Use natural Malaysian phrasing that suits university students.
- **Code, identifiers and comments are in English.**
- Keep message content (the catches, their verdicts and their red flags) as data in `Assets/Data`, not hard-coded in scripts.
- **Links are always plain text.** A link in a message, or anywhere else in the game, must never be tappable, clickable or openable: no `Application.OpenURL`, no TMP `<link>` tags that do anything, no hyperlink handlers. Show it as text, with the same styling as the rest of the message.
- Example scam messages must be clearly fictional:
  - **Phone numbers** must be obviously fake, with `0000` in the middle (e.g. `+60 11-0000 4471`).
  - **Look-alike domains** (e.g. `lhdn-gov.top`) are allowed because spotting them is the teaching point. They are safe only because links are never openable.
  - Don't use real people, and never reproduce a real organisation's logo.

## Message data

- `ScamMessage` (ScriptableObject, `Assets/Scripts/Data`) has these fields: channel (SMS / WhatsApp / Emel), sender, timeText, body, optional link, isScam, and up to 3 `RedFlag`s.
- A `RedFlag` is the exact text to underline (`highlightText`) plus a BM explanation. The highlight is searched in the sender, then the body, then the link.
- `DayDeck` is the list of messages for one Hari.
- `DayCatalog` (`Assets/Data/DayCatalog.asset`) lists every Hari: `dayNumber`, `locationName` and `deck`. A day with no deck shows as locked ("Terkunci") on Pilih Hari. Unlock rules beyond that are not decided yet.
- The menu item **Pukat Scam → Create Sample Day 1** builds `Assets/Data/Day1` from `Assets/Scripts/Editor/SampleDayCreator.cs`, and sets Day 1 (Kuala Sepetang) in the catalog, adding locked Days 2–5 if they are missing. Running it again overwrites those assets in place.

## Game flow and scenes

Splash → Kod pemain (optional playtest code, every launch) → 2 onboarding cards (first launch only) → Jeti Utama → Pilih Hari → Taklimat Hari → Catch → Hari Selesai (MAIN SEMULA replays the day; KEMBALI KE JETI goes back to Jeti Utama). Jeti Utama also opens **Dah Terkena Scam?** (NSRC 997, bank, Semak Mule PDRM, laporan polis, kata laluan/2FA; information only, nothing dials or opens). **Tetapan** (tab bar) has the sound on/off switch (`SoundToggle`). Ensiklopedia and Profil are disabled "Akan datang" placeholders.

| Scene (build index) | Contents | Builder |
|---|---|---|
| `Splash` (0) | Splash, Kod pemain, onboarding cards 1–2 (`SplashController`) | `FrontEndSceneBuilder.BuildSplash` |
| `Jeti` (1) | Jeti Utama, Pilih Hari, Taklimat Hari, Dah Terkena Scam?, Tetapan (`JetiController`, `DaySlotView`, `SoundToggle`, `PlaytestExport`) | `FrontEndSceneBuilder.BuildJeti` |
| `Catch` (2) | Core gameplay (see below) | `CatchSceneBuilder.Build` |

- All three scenes are **generated**: **Pukat Scam → Build All Scenes** (or the per-scene menu items) rebuilds them from scratch and sets the build order. Change the builders, never hand-edit the scenes. Shared builder helpers are in `Assets/Scripts/Editor/UiBuild.cs`; the jetty scenery and the paper message note are in `SceneryBuild.cs`.
- `GameSession` (static) carries the picked day into Catch and holds scene loading; `SceneNames` holds the scene names. Opening Catch directly in the Editor plays `fallbackDayNumber` from the catalog.
- `ProgressStore` saves to PlayerPrefs, under keys starting `pukatscam.`: `onboardingSeen`, and `bestScore.day{n}` (best Mata per Hari, shown on Hari Selesai and Pilih Hari). **Pukat Scam → Reset Saved Progress** clears them. The Tetapan setting `soundMuted` is kept by a reset.

## Catch scene (core gameplay)

- Rules live in `DayState` (plain C#, no Unity UI). `CatchGameController` runs the flow: show card → tide timer → verdict → feedback → next / Hari Selesai.
- Views live in `Assets/Scripts/UI`, under the `PukatScam.Views` namespace. Colours are in `Palette.cs`. `NoteLayout` sizes the message note to its text (the body auto-sizes 11–15 pt to fit).
- **Mod Kanta** (`LensPanel`): **periksa** spends one of 2 charges per Hari (`DayState.TryUseLens`), stops the tide and shows the message with each flag in coral and underlined, a numbered marker in the gutter right of the note level with the flag's line, and the "Tanda bahaya" list under the note. At 0 charges periksa is dimmed and disabled. After an Alamak! on a scam, the same panel opens for free with SETERUSNYA.
  - `RedFlagLocator` finds flags (sender → body → link) for both the game and the Create Sample Day 1 check. `FlagMarkup` wraps message text in `<noparse>` and uses only `<color>` and `<u>` tags. No `<link>` tags.
- The pause screen is **Jeda**. Pausing hides the card, so a message can't be read while the tide is stopped.
- Feedback: sounds play through `SoundFx.Play(Sfx.…)`: Catch when a message comes up, Tepat / Alamak on answers, Tap on every builder-made button (`TapSound`, added by `UiBuild.WithTap`). A wrong answer (timeouts too) also vibrates the phone (`Haptics.Wrong`, Android only; not affected by the sound setting).
- Motion: `Bob` gives the message note a slow sway (it hangs from the hook), the bobbers a bob and rock, and the Splash waves a drift. `SwipeCard` lifts the card slightly while held and eases its tilt after the finger.
- Hari Selesai hides the play UI and shows the result sheet over open sea: scam accuracy and genuine accuracy as "correct/seen · %" (`DayState.ScamsReleased`/`ScamsSeen`, `GenuineKept`/`GenuineSeen`), mistakes, overall accuracy, average decision time, Mata and best score.

## Playtest logging (user testing)

- `PlaytestLog` (static, `Assets/Scripts/Gameplay`) writes one CSV per session (app launch) to `Application.persistentDataPath/playtest/session_{yyyyMMdd-HHmmss}[_{code}].csv`, appending a row as each catch resolves. On Android that is `/storage/emulated/0/Android/data/com.USAS.PukatScam/files/playtest/`.
- Columns: `session_id, timestamp, player_code, day, catch_number, message_id` (the message asset's name), `channel, is_scam, verdict` (`scam` / `genuine` / `none` on a timeout), `correct, decision_seconds, lens_used, timed_out`.
- Decision time runs from the catch appearing until the verdict is committed (drag released past the threshold or a button, via `SwipeCard.Committed`). Mod Kanta time counts; Jeda does not.
- **Kod pemain**: optional, letters and digits only, upper case, max 6 (e.g. `P01`). Never collect names or other personal data; the screen says so.
- Tetapan hides an **Eksport data** panel: tap the version line 5 times. The button shows the folder, this session's file and the file count, and copies the folder path.

## Portfolio captures

- **Pukat Scam → Portfolio → Capture Screenshots** saves `Portfolio/Screenshots/01-splash.png` … `07-hari-selesai.png` at the Game view's size (set it to 1080 × 2340 first). **Record Gameplay Video** records `Portfolio/pukat-scam-gameplay.mp4` (720 × 1560, 30 fps, H.264 + audio) with Unity Recorder (`com.unity.recorder`). `Portfolio/` is git-ignored.
- `PortfolioCapture` opens Splash and arms the job; `PortfolioDriver` plays the game by script in Play mode (taps, finger-like card drags, Mod Kanta), pumped from `EditorApplication.update` and timed in game time. Afterwards it restores saved progress, the Run In Background setting, and deletes the playtest CSVs the run made.
- From the unity CLI: call `PortfolioCapture.Prepare(PortfolioDriver.Job.Screenshots|Video)`, then `unity command editor.playmode start` (the Editor's own EnterPlaymode doesn't tick the game while the Editor is unfocused).

## Visual design (Figma)

- Source: Figma file `zxscVVlKSQc8sbAWjA1Q4V`, page "Pukat Scam — Mobile" (frames 01 Splash, 05 Jeti Utama, 11 Tangkapan — SMS, 15 Mod Kanta, 19 Hari Selesai, plus onboarding, Taklimat, Jeda, Dah terkena scam?). The design is the reference for layout; features it shows that the game doesn't have (syiling, streaks, stars, map/Peta, Kedai Umpan, Cabaran hari ini, a TELEFON 997 button, a player name) are not built unless asked.
- Builders lay out in **Figma points**: a 390 × 844 frame scaled by `UiBuild.K` (1080 / 390) onto a centred 1080 × 2340 `Stage`. `Fig(x, y, w, h)` places from the top-left like Figma; `FigC` adds a rotation (Figma degrees, clockwise). Backgrounds stretch past the stage for other aspect ratios.
- Shadows are hard offset copies (no blur), as in the design. Buttons are `SignButton`s (nailed boards: coral, wood or paper) with Permanent Marker labels.
- **Fonts** (Google Fonts, licences next to the files in `Assets/Art/Fonts`): Caveat Bold for titles and numbers, Patrick Hand for UI text, Permanent Marker for sign buttons, Courier Prime (Regular/Bold) for message bodies and links. **Pukat Scam → Build Font Assets** makes the TMP font assets (static atlases: ASCII plus « » · – — ‘ ’ “ ” … • × é; anything else falls back to LiberationSans). Add characters to `FontAssetBuilder.Extra` and run **Rebuild Font Assets** if new text needs them.
- **Art** is in `Assets/Art/Sprites/{Scene,UI,Icons}`, exported from Figma at 2x (sky texture, sun, clouds, kampung, waves, jetty, Pak Mat, rods and lines per screen, bobber, tape, nails, icons). `ArtImport` (an AssetPostprocessor) sets their import settings; `UI/RoundRect.png` is the 9-sliced shape for every rounded panel, pill and circle. Rods and lines are separate sprites per screen because the pose differs.
- **Sounds** are placeholders synthesised by `SoundAssetBuilder` (**Pukat Scam → Create Placeholder Sounds**) into `Assets/Audio/Sfx`: `Catch`, `Tepat`, `Alamak`, `Tap` (.wav). To use real sounds, replace those files and keep the names; don't run the menu item again or it overwrites them. Each scene has one `SoundFx` object (made by `UiBuild.CreateSoundFx`); the first one loaded survives scene changes and the camera carries the AudioListener.

## Folder layout

```
Assets/
  Scripts/   C# code
  Scenes/    Unity scenes
  Data/      message content and ScriptableObjects / JSON
  Art/       sprites, backgrounds, fonts
  Audio/     SFX and music
  Prefabs/   reusable GameObjects
  UI/        UI prefabs, sprites and styles
  Settings/  URP / renderer assets (from the template)
```

## Working with the Editor

- The project has the `com.unity.pipeline` package, so a running Editor can be driven with the `unity` CLI (`unity status`, `unity command ...`, `unity command script eval ...`).
- Prefer driving the Editor over hand-editing `.unity`, `.prefab` or `.asset` YAML.
- Create assets and folders through the Editor so it writes the `.meta` files. Always commit `.meta` files.
