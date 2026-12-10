# PROGRESS REPORT 4

**Course:** Augmented Reality - 20261  
**Project code:** 26111  
**Project title:** Fire and Emergency Safety Drill  
**Design thinking page (e.g. Figma):** `[Insert Figma web link]`  
**Members:** 1. Trần Đức Anh - 20231557; 2. Đoàn Văn Phú - 20231621  
**Reported working period:** 06/12/2026 to 18/12/2026  

---

## 1. Summary of latest progress

In Period 4, the team refactored and unified the codebase into the new modular `FireDrill` architecture (`Core`, `Calibration`, `Hazards`, `Audio`, `UI`, `Data`, `Platform`, `Editor`, `Tests/EditMode`), shifting from pop-up multiple-choice prompts during the drill to **physically enacted AR actions** (walk, crouch under descending smoke, avoid fire/bag traps, evacuate via Door B, and hold at the assembly point for 3 s).

Key completed work in Period 4:
- **Refactored & Merged Architecture:** Replaced duplicate scripts with one unified state machine (`DrillManager.cs`), two-tap room calibration (`CalibrationController.cs`, `RoomLayout.cs`) that scales to any room (`3.0–8.0 m`), and `scenarios.json` driving all tunable parameters and the 8-question debrief quiz.
- **Core AR Mechanics (M1–M3):** Implemented spreading fire (`FireHazard.cs` with `0.5 m` lethal core and `0.15 m` re-arm margin), descending smoke layer (`SmokeLayer.cs`, `1.05*H` to `0.70*H` over `40 s`), pure-C# air depletion/recovery (`AirModel.cs`, `12 s` depletion, `1/6` crouch refill), screen vignette & red flash (`DrillUI.cs`), bag trap (`BagTrap.cs`), Door B + `3 s` assembly circle (`ExitZone.cs`), procedural audio (`AlarmAudio.cs`: alternating `880/660 Hz` alarm, fire crackle, cough), and rate-limited haptics (`Haptics.cs`).
- **Android 60 FPS Pipeline & Automated Tests:** Added `FpsMeter.cs` (target `60 fps`, `vSyncCount = 0`, automatic `Performance mode` halving particle emission if FPS < 50 for `3 s`), `AndroidBuildMenu.cs` (IL2CPP, ARM64, OpenGLES3, Portrait, `com.firedrill.ar`), and **12/12 passing Unity EditMode tests** (`RoomLayoutTests`, `ScoreAndStarsTests`, `SmokeAndAirTests`).
- **User Evaluation & Media Prep:** `[Insert status after running on device: e.g., Online pre/post quiz and SUS forms built; 5–10 participants tested on phone; demo clip recorded]`.

**Not finished (moved to Period 5: 19/12 - 23/12):**
- Final polish of the 20–30 page Final Report, 10–12 min presentation video, and final repository/submission checks.
- `[Move any remaining device/user-test item here if not yet completed by 18/12]`.

**Cumulative progress:** about **85%** of the whole project.

---

## 2. Review of technical activities

Activities continue the numbering from Report 3 (Activities 1–23).

### Activity 24: Unified Architecture, Two-Tap Calibration & Room Scaling (Owner: Member 1)
- Implemented `RoomLayout.cs` and `CalibrationController.cs` to replace single-tap placement with two-tap calibration (`S` at start, `E` at Door B):
  - `H = clamp(camera.y - S.y, 1.0, 2.0)`
  - `f = normalize(E - S)` (horizontal), `r = Vector3.Cross(Vector3.up, f)`, `L = |E - S|` (`3.0 <= L <= 8.0 m`)
  - `world = S + r*(u*L) + f*(v*L)`, `y = S.y`, radius scale `clamp(L / 5, 0.7, 1.4)`.
- Created `.asmdef` boundaries (`FireDrill.asmdef`, `FireDrill.Editor.asmdef`, `FireDrill.Tests.asmdef`) and `SceneBuilderMenu.cs` (`Fire Drill > Setup AR Drill Scene`) to generate `Assets/Scenes/FireDrillAR.unity` cleanly on Unity `6000.6.4f1`.
- **Status:** Done (5/5 EditMode tests pass in `RoomLayoutTests.cs`).

### Activity 25: Fire Spread, Bag Trap, Exit B & Assembly Point Mechanics (Owner: Member 1)
- Implemented `FireHazard.cs` (radial spread `1.0 m -> 1.8 m` over `60 s`, lethal `0.5 m` core `"Burned"`, `0.15 m` re-arm margin, procedural flame particles), `BagTrap.cs` (`-10` pts, `"Do not waste time on belongings"`), and `ExitZone.cs` (Door B prompt `"Go to the assembly point"` + `3 s` assembly circle with yellow progress ring).
- Implemented `DrillResultBuilder.cs` and `DrillMath.cs` for `S = max(0, 100 - 10*nh - 10*nw - 0.5*max(0, t - 90))`, PASS rule (`reachedAssemblyPoint && S >= 70`), and star thresholds (`90 / 80 / 70`).
- **Status:** Done (4/4 EditMode tests pass in `ScoreAndStarsTests.cs`).

### Activity 26: Descending Smoke Layer, Air Bar, Vignette & Procedural Audio (Owner: Member 2)
- Implemented `SmokeLayer.cs` (URP Unlit semi-transparent gray plane lowering linearly from `1.05*H` to `0.70*H` over `40 s`, plus drifting smoke particles) and `AirModel.cs` (pure C#, `12 s` depletion, `1/6` crouch refill, `0..1` clamp).
- Built procedural audio in `AlarmAudio.cs` (alternating `880/660 Hz` alarm loop, proximity-scaled fire crackle, periodic smoke cough) and rate-limited `Haptics.cs` (`Handheld.Vibrate()` max once/sec).
- **Status:** Done (3/3 EditMode tests pass in `SmokeAndAirTests.cs`).

### Activity 27: Runtime uGUI, Debrief Quiz, CSV Logger & 60 FPS Optimization (Owner: Member 2)
- Built `DrillUI.cs` and `UiText.cs` (Screen Space Overlay `1080x1920`, safe area applied, buttons >= `130 px` — resolving BUG-01 from Report 3, runtime radial vignette texture, red hazard flash, Result action checklist, 8-question shuffled Debrief Quiz, and Quiz Result screen).
- Implemented `FpsMeter.cs` (zero-GC cached HUD strings, `targetFrameRate = 60`, `vSyncCount = 0`, `NeverSleep`, automatic `Performance mode` particle reduction) and `DrillLogger.cs` (`drill_log.csv`, UTF-8, invariant culture).
- **Status:** Done in code; `[Update after phone test: verified on Android / iOS]`.

### Activity 28: Android Build Pipeline & On-Device Verification (Owner: Member 1 & Member 2)
- **Member 1:** Configured `AndroidBuildMenu.cs` (`IL2CPP`, `ARM64`, `OpenGLES3`, `Portrait`, `Optimized Frame Pacing`, `com.firedrill.ar`, `Always Included Shaders`) and `README.md` mobile URP checklist (HDR off, MSAA off/2x, Shadows off, Render Scale 1.0).
- **Member 2:** Authored step-by-step `docs/TEST_CHECKLIST.md` covering plane detection, small/large room calibration, all hazard/smoke/exit states, CSV output, quiz, and FPS targets (`avg >= 58`, `min >= 45`).
- **On-device test results:** `[Fill in actual device model, Android/iOS version, screenshots, measured avg/min FPS, and plane detection timing from docs/TEST_CHECKLIST.md]`.
- **Status:** `[In progress / Done after physical phone run]`.

### Activity 29: User Study (Pre/Post Quiz & SUS) & Demo Recording (Owner: Member 2 — User Study; Member 1 — Demo Video)
- **Member 2:** `[Insert link to online Pre/Post Quiz & SUS Google Form, participant count (5–10), average Pre-test vs Post-test score, and SUS score (0–100)]`.
- **Member 1:** `[Insert 2–3 min demo clip recording status & link showing calibration, fire/smoke mechanics, crouch recovery, Door B exit, and debrief]`.
- **Status:** `[In progress / Done]`.

---

## 3. Personal contribution (50% / 50% Equal Split)

### Member 1: Trần Đức Anh — 20231557 (50%)
- **Technical:** Designed & implemented project `.asmdef` structure, `SceneBuilderMenu.cs`, `AndroidBuildMenu.cs`, `RoomLayout.cs`, `CalibrationController.cs`, `PlaceholderFactory.cs`, `FireHazard.cs`, `BagTrap.cs`, `ExitZone.cs`, `DrillResultBuilder.cs`, and `DrillMath.cs`.
- **Testing & Media:** Wrote `RoomLayoutTests.cs` & `ScoreAndStarsTests.cs` (9/12 tests), verified Unity batchmode compilation, and led on-device calibration/FPS testing + 2–3 min demo clip recording.
- **Self-assessed completion of assigned work:** 90% (remaining: final demo clip edit & Final Report technical sections).

### Member 2: Đoàn Văn Phú — 20231621 (50%)
- **Technical:** Designed & implemented `scenarios.json`, `ScenarioData.cs`, `SmokeLayer.cs`, `AirModel.cs`, `AlarmAudio.cs`, `Haptics.cs`, `FpsMeter.cs`, `TouchInput.cs`, `DrillLogger.cs`, `UiText.cs`, `DrillUI.cs` (safe area, vignette, air bar, result, debrief quiz), and `DrillManager.cs` integration.
- **Testing & User Study:** Wrote `SmokeAndAirTests.cs` (3/12 tests + CSV test), authored `README.md`, `CREDITS.md`, `docs/TEST_CHECKLIST.md`, and led the 5–10 participant user study (Pre/Post quiz + SUS analysis).
- **Self-assessed completion of assigned work:** 90% (remaining: final SUS/quiz chart & Final Report evaluation sections).

---

## 4. Developed code review

### Source code added / updated
| File | Responsibility |
| :--- | :--- |
| `Assets/Data/scenarios.json` & `ScenarioData.cs` | Tunable config, Scenario 1 layout, Scenario 2 (disabled), 8 debrief questions |
| `DrillManager.cs` | Main state machine (Start -> Scenario -> Scan -> Calibrate S/E -> Countdown -> Drill -> Result -> Debrief -> QuizResult) |
| `DrillMath.cs` & `DrillResultBuilder.cs` | Pure horizontal distance, scoring, PASS/FAIL, stars, smoke height factor, action checklist |
| `RoomLayout.cs` & `CalibrationController.cs` | Two-tap calibration (`3–8 m`), normalized `(u, v)` to world, radius scaling |
| `PlaceholderFactory.cs` | Primitive placeholders (shadows off, no extra colliders, cached materials & soft texture) |
| `FireHazard.cs`, `BagTrap.cs`, `ExitZone.cs` | Spreading fire + core burn, bag trap, Door B & `3 s` assembly circle with progress ring |
| `SmokeLayer.cs` & `AirModel.cs` | Descending smoke plane (`1.05*H -> 0.70*H`), drifting particles, `12 s` depletion / `1/6` refill |
| `AlarmAudio.cs` & `Haptics.cs` | Procedural `880/660 Hz` alarm, fire crackle, cough, rate-limited `Handheld.Vibrate()` |
| `FpsMeter.cs` & `TouchInput.cs` | `60 fps` setup, zero-GC FPS stats, `Performance mode`, Input System guarded touch wrapper |
| `DrillUI.cs` & `UiText.cs` | Runtime uGUI (`1080x1920`, safe area, >=`130 px` buttons, air bar, vignette, red flash, debrief) |
| `DrillLogger.cs` | UTF-8 invariant-culture `drill_log.csv` writer |
| `AndroidBuildMenu.cs` & `SceneBuilderMenu.cs` | Android IL2CPP/ARM64/GLES3 build settings, APK builder, AR scene generator |

**Git branch & commits:** `feature/mvp-scenario1` — `0fe7dda` (Project init), `4da8d68` (M1), `a5afaed` (M2), `7539fa5` (M3).

### Automated EditMode Test Results (Unity `6000.6.4f1`, 0 compiler errors, 0 warnings)
| Suite | Tests | Result | Verified Behaviour |
| :--- | :---: | :--- | :--- |
| `RoomLayoutTests` | 5 | **5/5 PASS** | `+Z` & diagonal frame mapping, `extraForwardMeters`, `3–8 m` validation, `0.7–1.4` scale, JSON load |
| `ScoreAndStarsTests` | 4 | **4/4 PASS** | `Score(1,1,150,120)=65`, `Score(1,0,150,120)=75`, no penalty below `t0`, clamp `>= 0`, `90/80/70` stars & PASS |
| `SmokeAndAirTests` | 3 | **3/3 PASS** | Smoke factor `1.05 / 0.70 / 0.70` at `0 / 40 / 100 s`, `12 s` air depletion, `1/6` refill, `0..1` clamp, CSV row |

### Manual Device Test Summary (from `docs/TEST_CHECKLIST.md`)
`[Insert actual pass/fail results for 1.1–1.4, 2.1–2.6, 3.1–3.4, and 4.1 after running Builds/FireDrill.apk on your Android phone]`

---

## 5. TODO (Next period: 19/12/2026 - 23/12/2026)

| Task | Owner | Target date |
| :--- | :--- | :--- |
| Finalize Demo Clip (2–3 min) & verify Android APK final build (`Builds/FireDrill.apk`) | Member 1 | 19/12 - 20/12 |
| Finalize User Study analysis (Pre/Post quiz & SUS charts/tables) | Member 2 | 19/12 - 20/12 |
| Write Final Report (Technical architecture, AR calibration, algorithms, implementation) | Member 1 | 20/12 - 22/12 |
| Write Final Report (Design thinking, UX/UI, evaluation results, conclusion) | Member 2 | 20/12 - 22/12 |
| Record 10–12 min Presentation Video (both members present their halves) | Both | 21/12 - 22/12 |
| Final repository cleanup, submission check & Report 5 | Both | 23/12 |
