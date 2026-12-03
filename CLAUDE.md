# Pukat Scam

A 2D portrait mobile game about spotting phishing, written in **Bahasa Malaysia** for university students. Built by USAS.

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
- **Player Settings:** Company `USAS`, Product `Pukat Scam`, Android id `com.USAS.PukatScam`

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

Splash → 2 onboarding cards (first launch only) → Jeti Utama → Pilih Hari → Taklimat Hari → Catch → Hari Selesai (MAIN SEMULA replays the day; KEMBALI KE JETI goes back to Jeti Utama). Jeti Utama also opens **Dah Terkena Scam?** (bank, NSRC 997, laporan polis). Ensiklopedia, Profil and Tetapan are disabled "Akan datang" placeholders.

| Scene (build index) | Contents | Builder |
|---|---|---|
| `Splash` (0) | Splash, onboarding cards 1–2 (`SplashController`) | `FrontEndSceneBuilder.BuildSplash` |
| `Jeti` (1) | Jeti Utama, Pilih Hari, Taklimat Hari, Dah Terkena Scam? (`JetiController`, `DaySlotView`) | `FrontEndSceneBuilder.BuildJeti` |
| `Catch` (2) | Core gameplay (see below) | `CatchSceneBuilder.Build` |

- All three scenes are **generated**: **Pukat Scam → Build All Scenes** (or the per-scene menu items) rebuilds them from scratch and sets the build order. Change the builders, never hand-edit the scenes. Shared builder helpers are in `Assets/Scripts/Editor/UiBuild.cs`.
- `GameSession` (static) carries the picked day into Catch and holds scene loading; `SceneNames` holds the scene names. Opening Catch directly in the Editor plays `fallbackDayNumber` from the catalog.
- `ProgressStore` saves to PlayerPrefs, under keys starting `pukatscam.`: `onboardingSeen`, and `bestScore.day{n}` (best Mata per Hari, shown on Hari Selesai and Pilih Hari). **Pukat Scam → Reset Saved Progress** clears them.

## Catch scene (core gameplay)

- Rules live in `DayState` (plain C#, no Unity UI). `CatchGameController` runs the flow: show card → tide timer → verdict → feedback → next / Hari Selesai.
- Views live in `Assets/Scripts/UI`, under the `PukatScam.Views` namespace. Placeholder colours are in `Palette.cs`.
- **Mod Kanta** (`LensPanel`): **periksa** spends one of 2 charges per Hari (`DayState.TryUseLens`), stops the tide and shows the message with each flag underlined in red plus a numbered marker, and the "Tanda bahaya" list. At 0 charges periksa is dimmed and disabled. After an Alamak! on a scam, the same panel opens for free with SETERUSNYA.
  - `RedFlagLocator` finds flags (sender → body → link) for both the game and the Create Sample Day 1 check. `FlagMarkup` wraps message text in `<noparse>` and uses only `<u>` and `<space>` tags. No `<link>` tags.
- The pause screen is **Jeda**. Pausing hides the card, so a message can't be read while the tide is stopped.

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
