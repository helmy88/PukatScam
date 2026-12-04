<div align="center">

# 🎣 Pukat Scam

**A mobile game about spotting phishing scams, in Bahasa Malaysia, for university students.**

*Tarik pukat, kenal penipu.*

![Unity](https://img.shields.io/badge/Unity-6.6-000000?logo=unity)
![Platform](https://img.shields.io/badge/platform-Android-3DDC84?logo=android&logoColor=white)
![Language](https://img.shields.io/badge/bahasa-Melayu-CC0000)
![Version](https://img.shields.io/badge/version-0.1-blue)
![Status](https://img.shields.io/badge/status-prototype-orange)
![AI-assisted](https://img.shields.io/badge/AI--assisted-Claude%20Code-D97757)

<img src="docs/gameplay.gif" width="300" alt="Pukat Scam gameplay: Splash, Jeti, Taklimat, Mod Kanta, swiping catches, Hari Selesai">

</div>

---

## About the game

You play **Pak Mat**, fishing from a kampung jetty. Every catch you reel in is a message: an **SMS**, a **WhatsApp** message or an **e-mel**. Some are genuine. Some are scams. Before the tide goes out, you decide: **Lepas** (release it, it's a scam) or **Simpan** (keep it, it's genuine).

Scams aimed at students in Malaysia (fake parcel fees, "kerja sambilan" offers, tax refunds, police impersonation, a friend's "new number" asking for money) work because they arrive in familiar channels and push you to act quickly. **Pukat Scam** turns spotting them into a quick daily habit: read carefully, look for the warning signs, decide.

## Screenshots

<table>
  <tr>
    <td align="center"><img src="docs/screenshots/01-splash.png" width="200"><br><sub><b>Splash</b></sub></td>
    <td align="center"><img src="docs/screenshots/02-jeti-utama.png" width="200"><br><sub><b>Jeti Utama</b>: main menu</sub></td>
    <td align="center"><img src="docs/screenshots/03-catch-sms.png" width="200"><br><sub><b>Tangkapan</b>: an SMS with the Air surut timer</sub></td>
    <td align="center"><img src="docs/screenshots/04-swipe.png" width="200"><br><sub><b>Leret kiri</b>: swipe left to Lepas</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="docs/screenshots/05-mod-kanta.png" width="200"><br><sub><b>Mod Kanta</b>: 3 red flags explained</sub></td>
    <td align="center"><img src="docs/screenshots/06-alamak.png" width="200"><br><sub><b>Alamak!</b>: feedback on a wrong answer</sub></td>
    <td align="center"><img src="docs/screenshots/07-hari-selesai.png" width="200"><br><sub><b>Hari Selesai</b>: score and accuracy</sub></td>
    <td></td>
  </tr>
</table>

## How to play

| | Action | Meaning |
|---|---|---|
| ⬅️ | **Swipe left: Lepas** | Release it. You think the message is a **scam**. |
| ➡️ | **Swipe right: Simpan** | Keep it. You think the message is **genuine**. |
| 🌊 | **Air surut** | The tide timer for each catch. If it runs out, it counts as a wrong answer. |
| 🔍 | **Mod Kanta** | Lens mode. Underlines **up to 3 red flags** in the message and explains each one. 2 uses per day. |
| 🪱 | **Umpan** | Bait (lives). You start each day with 3. Every wrong answer costs 1. At 0 the day ends. |
| ⭐ | **Mata** | Points. +10 for every correct answer. |

One **Hari** (day) is **10 catches**. At the end, **Hari Selesai** shows how many scams you released, how many genuine messages you kept, your overall accuracy, your average decision time and your best score.

## Features

- **Swipe-card gameplay** with a paper note that tilts and follows your finger, and **LEPAS** / **SIMPAN** stamps.
- **Three channels:** SMS, WhatsApp and e-mel.
- **Mod Kanta:** the warning signs are underlined in the message itself, numbered, and explained in plain BM.
- **Learn from mistakes:** after a missed scam, the red flags open automatically so you see what you missed.
- **Dah Terkena Scam?:** what to do if you've already been scammed (NSRC 997, your bank, Semak Mule, a police report, changing passwords and turning on 2FA). It is information only; nothing in the game dials a number or opens a link.
- **Hand-drawn look:** a kampung jetty with bobbing floats, drifting waves, handwritten fonts and nailed wooden sign buttons.
- **Sound and vibration:** placeholder sound effects, a vibration on wrong answers, and a mute switch in Tetapan.
- **Playtest logging for research:** an optional anonymous player code (e.g. `P01`), with one CSV row per catch (verdict, correct or not, decision time, Mod Kanta used, timed out) and a hidden export panel in Tetapan.

## Day 1: Kuala Sepetang

The first day has 10 catches that cover common scam patterns:

| Scam pattern | Channel |
|---|---|
| Parcel held, pay a small fee | SMS |
| "Kerja sambilan": like videos, pay a deposit | WhatsApp |
| Tax refund from a look-alike domain | E-mel |
| Fake police officer, "don't tell anyone" | SMS |
| A friend's "new number" asking to borrow money | WhatsApp |
| E-wallet "frozen", log in to verify | SMS |

They are mixed with genuine messages (a bank card alert, a message from Mak, a university notice, a delivery update), so you have to read, not just guess.

## Tech stack

- **Unity 6.6** (`6000.6.11f1`), **C#**, **URP 2D**
- **uGUI** at a 1080 × 2340 portrait reference resolution
- **Input System** for swipes
- **Android**: API 26+, IL2CPP, ARM64
- **Unity Recorder**: used only for the portfolio capture tools

## Getting started

1. Clone the repository and open it in **Unity 6.6** (`6000.6.11f1`) with Android Build Support installed.
2. Open `Assets/Scenes/Splash.unity` and press **Play**. Set the Game view to **1080 × 2340** (portrait).
3. To build for Android, use **Pukat Scam → Android → Build APK**. It writes `Builds/PukatScam.apk`.

Other useful menu items:

| Menu | What it does |
|---|---|
| **Pukat Scam → Build All Scenes** | Rebuilds Splash, Jeti and Catch from code (the scenes are generated, not hand-edited). |
| **Pukat Scam → Create Sample Day 1** | Rebuilds the Day 1 message data in `Assets/Data/Day1`. |
| **Pukat Scam → Reset Saved Progress** | Clears onboarding and best scores. |
| **Pukat Scam → Portfolio → …** | Captures the screenshots and the gameplay video in this README. |

## Project structure

```
Assets/
  Scripts/
    Data/       ScamMessage, RedFlag, DayDeck, DayCatalog (ScriptableObjects)
    Gameplay/   DayState (rules), CatchGameController, ProgressStore, PlaytestLog
    UI/         Views: SwipeCard, LensPanel, DayEndPanel, Splash, Jeti …
    Editor/     Scene builders, sample data, Android build, portfolio tools
  Data/         Message content (Day 1 deck, day catalog)
  Art/          Sprites, fonts, app icon
  Audio/        Sound effects
docs/           README screenshots and GIF
```

## Roadmap

- [x] Core swipe gameplay, Air surut timer, Umpan and Mata
- [x] Mod Kanta red-flag lens
- [x] Full game flow, onboarding and saved best scores
- [x] Visual design, motion, sound and vibration
- [x] Playtest logging for user studies
- [ ] More days (Days 2–5 are locked for now)
- [ ] Final sound effects
- [ ] Ensiklopedia (a scam glossary) and Profil
- [ ] Testing with students

## ⚠️ Disclaimer

- **For education only.** Pukat Scam is a learning tool to help people recognise phishing and scam messages. It is not legal, financial or security advice.
- **Every message in the game is fictional.** The scam messages were written to teach common patterns. They are not copies of real messages, and the senders, amounts and reference numbers are made up.
- **No affiliation with any organisation.** The game mentions names such as Pos Laju, Shopee, LHDN, Maybank, PDRM and Touch 'n Go only to show how scammers pretend to be organisations people trust. The project is not affiliated with, endorsed by or sponsored by any of them, and it uses **none** of their logos or branding. A message using their name in the game says nothing about the real organisation.
- **Fake phone numbers.** Every phone number in a scam message has `0000` in the middle (e.g. `+60 11-0000 4471`) so that it is obviously not real. Don't call them.
- **Don't visit the links.** Web addresses in the game (e.g. `lhdn-gov.top`) are made-up look-alike domains used to teach the warning signs. In the game they are plain text and can never be tapped or opened. **Don't type them into a browser.** Someone may have registered them, and they could be unsafe.
- **Privacy.** The game collects no names, phone numbers, e-mails or other personal data. Playtest logs stay on the device and hold only an optional anonymous code (e.g. `P01`) and in-game answers.
- **If you've been scammed in Malaysia**, call the **National Scam Response Centre (NSRC) at 997** as soon as possible, contact your bank, and make a police report. Check the official websites for the latest guidance.

## Credits

- Created by **[@helmy88](https://github.com/helmy88)**: game concept, rules, visual design (Figma) and project direction.
- Fonts from Google Fonts: Caveat, Patrick Hand, Permanent Marker and Courier Prime. Their licences are in `Assets/Art/Fonts`.
- Art was exported from the project's Figma design. The sound effects are generated placeholders.

## 🤖 AI-assisted development

This project was **not written 100% by hand**. It was built with the help of **[Claude Code](https://claude.com/claude-code)**, an AI coding assistant from Anthropic.

- **@helmy88** came up with the idea, the gameplay rules and the visual design, decided what to build, and reviewed and tested the results.
- **Claude Code** wrote much of the C# code and the editor tools that generate the scenes, drafted the sample message text and this README, and helped with testing and debugging in the Unity Editor.

Commits made with AI help have a `Co-Authored-By: Claude` line in their message.
