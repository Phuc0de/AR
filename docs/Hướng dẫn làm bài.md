# ROLE
You are a senior Unity AR engineer. Implement the feature set below in this Unity project. Work in small steps, keep the project compiling after every step, and make one git commit per milestone with a clear message. Work on branch `feature/mvp-scenario1`.

# PROJECT CONTEXT
- University AR course project "Fire and Emergency Safety Drill" (2 students), deadline 23/12/2026. Scope is an MVP of ONE playable scenario: "Fire in the classroom".
- The learner walks through a real room with a phone. Virtual fire, smoke and exits are placed in the real room. The learner must PERFORM the right actions physically (walk, crouch, choose the right door). There are NO multiple-choice popups during the drill.
- FIRST TARGET: Android (ARCore), stable 60 fps. iOS (ARKit) comes later, so keep the code cross-platform: no platform-specific APIs except Handheld.Vibrate().
- Use the Unity version already in ProjectSettings/ProjectVersion.txt (do not upgrade). URP, AR Foundation 6.x, AR Mobile template scene. The project may use the NEW Input System only: never call UnityEngine.Input without `#if ENABLE_INPUT_SYSTEM ... #else ... #endif` guards.
- Project root: [PROJECT_PATH]. Unity editor executable for batch mode: [UNITY_PATH].

# SKELETON AND REFERENCE
The folder skeleton is described in README.md (Core, Calibration, Hazards, Audio, UI, Data, Platform, Editor, Tests/EditMode). Follow it. Create .asmdef files yourself: one runtime assembly `FireDrill` (references AR Foundation, XR Core Utils, Input System), one Editor assembly, one EditMode test assembly.
`docs/reference_prototype/*.cs.txt` is a small earlier prototype (hold/tap actions, zone triggers with 0.15 m margin, procedural fire particles, procedural alarm, IMGUI). Read it for ideas, reuse what is good, but build the new structure; those files are not compiled. If the project already has scripts under Assets/Scripts/FireDrill, read them first and keep: debrief quiz, DrillLogger, DrillMath.Score, TouchInput.

# MVP FEATURES (all required)

## 1. Flow and screens
Start screen (title, big Start button, note "Clear a free area of about 4 x 6 m") -> Scenario selection (card "Scenario 1: Fire in the classroom" playable; card "Scenario 2: Smoke in the corridor" disabled, label "Coming soon") -> Scan floor -> Calibration (two taps) -> Countdown 3-2-1 -> Drill -> Result -> Debrief quiz (8 questions, from scenarios.json) -> Quiz result with "Play again" and "Home".
UI is built from code (uGUI Canvas created at runtime, Screen Space Overlay, safe area applied, reference resolution 1080x1920, buttons at least 130 px high). All strings are English constants in one static class `UiText`. A `Font` field on the UI controller can be assigned a Vietnamese-capable font later.

## 2. Calibration and room scaling (works in ANY room)
- The learner stands at the start point S and taps the floor: S = plane hit point, H = camera.y - S.y (clamp 1.0 to 2.0 m).
- The learner walks to the far end of the room (where door B will be) and taps again: E. f = normalized horizontal direction S->E, r = Vector3.Cross(Vector3.up, f), L = horizontal distance S->E. Require 3.0 <= L <= 8.0 m, otherwise show a message and ask to tap again.
- Layout positions are NORMALIZED: world = S + r*(u*L) + f*(v*L), height y = S.y. Radii given in metres are scaled by clamp(L/5, 0.7, 1.4).
- Show a hint text and a small marker on S and E.

## 3. Layout for scenario 1 (normalized u = right, v = forward; stored in scenarios.json, not hard-coded)
- bag (trap): (0.06, 0.06), radius 0.35 m
- fire at door A (left wall): (-0.40, 0.40), hazard radius 1.0 m at start, spreads to 1.8 m over 60 s; fire core radius 0.5 m
- smoke source: same centre as the fire
- 3 desks (visual boxes only): (-0.15, 0.45), (0.20, 0.35), (0.15, 0.65)
- door B (correct exit): (0.0, 1.0) with a green glowing "EXIT" sign
- assembly point: 1.5 m beyond door B along f, green circle radius 0.8 m
Use primitive placeholders (a PlaceholderFactory) where no prefab is assigned; optional prefab slots for fire, smoke, exit sign, extinguisher.

## 4. Hazards and mechanics
- Fire: ParticleSystem created in code (or assigned prefab). Entering the fire zone = hazard contact: -10 points per entry (re-arm after leaving by 0.15 m), haptic, red screen flash, message "Do not go near the fire". Distance to fire core < 0.5 m = FAIL "Burned".
- Descending smoke layer (core mechanic): a semi-transparent gray plane (URP Unlit, alpha about 0.35) covers the room at height hs(t) above the floor, with a few drifting smoke particle systems below it. hs(t) goes linearly from 1.05*H at t=0 to 0.70*H at t=40 s, then stays.
  If camera height above floor > hs(t) the learner is "breathing smoke": the air bar drops (full to empty in 12 s of continuous exposure), a dark vignette (radial gradient texture generated at runtime) fades in with (1 - air), and a short cough sound plays now and then. If the camera is below hs(t) the air refills at 1/6 of the loss rate. Air empty = FAIL "Smoke inhalation". Show the air bar and the hint "Stay low under the smoke".
- Bag trap: entering the bag zone = -10 points, message "Do not waste time on belongings", haptic.
- Exit: reaching door B zone (radius 0.8 m scaled) shows "Go to the assembly point"; the learner then stands inside the assembly circle for 3 s (circle shows a progress ring); the drill ends as success.
- Entering door A's zone counts as a hazard contact (already covered by the fire zone).
- Timeout: FAIL "Time is up" at 180 s.

## 5. Audio and haptics (no external assets)
- Alarm: procedurally generated AudioClip, two alternating sine tones (880 and 660 Hz, about 0.4 s each), looped during the drill, stopped on finish.
- Fire crackle: low-volume filtered-noise loop, louder near the fire.
- Handheld.Vibrate() on hazard contact and on fail, rate-limited to once per second (class Haptics).

## 6. Score, pass and result
- S = max(0, S0 - a*nh - b*nw - c*max(0, t - t0)); nh = hazard/trap contacts, nw = wrong actions (kept at 0 for now, still shown). S0 = 100, a = 10, b = 10, c = 0.5 per second, t0 = 90 s. Keep DrillMath.Score and read all numbers from scenarios.json.
- PASS = reached the assembly point AND S >= 70. Stars: 3 if S >= 90, 2 if S >= 80, 1 if S >= 70. FAIL shows the reason and "Try again".
- Result screen: PASS/FAIL, score, time, stars, hazard contacts, minimum air, FPS average and minimum, a list of actions with check mark or cross and one sentence each (for example "Did not pick up the bag", "Went to exit B, the clear exit", "Stayed under the smoke layer"), buttons Debrief, Try again, Home.
- Record the learner path (camera x,z every 0.25 s) for a later path map (STRETCH).

## 7. Debrief and logging
Keep the 8-question debrief (shuffled options) and quiz result. Extend DrillLogger to write drill_log.csv: time, scenario, result (pass/fail/reason), seconds, score, hazard_contacts, min_air, stars, fps_avg, fps_min, quiz_correct, quiz_total. UTF-8, invariant culture.

# ANDROID AND 60 FPS REQUIREMENTS
- `Application.targetFrameRate = 60`, `QualitySettings.vSyncCount = 0`, `Screen.sleepTimeout = NeverSleep`.
- Editor menu `Fire Drill > Android > Apply build settings`: IL2CPP, ARM64 only, minimum API level 24, OpenGLES3 (turn off auto graphics API), portrait orientation, optimized frame pacing on, application identifier `com.firedrill.ar`, and add `Universal Render Pipeline/Lit` and `Sprites/Default` to Always Included Shaders (no magenta in builds). Menu `Fire Drill > Android > Build APK` writes Builds/FireDrill.apk using the enabled scenes.
- Performance budget: no per-frame GC allocations in Update/OnGUI-equivalent code (cache strings, no LINQ, no ToArray, no per-frame `new`); objects with colliders only where tapping is needed; shadows off on all drill renderers; total live particles under 300; fewer than 100 draw calls; reuse materials; create textures and audio once.
- `FpsMeter` (Platform): smoothed FPS shown small at the bottom-left during the drill. If the smoothed FPS stays below 50 for 3 s, halve particle emission (max 2 times) and show "Performance mode". FPS average and minimum (after the first 2 s of the drill) go to the result screen and the CSV.
- Document in README the 4 URP asset settings to check by hand for mobile: HDR off, MSAA off or 2x, shadows off, render scale 1.0.

# CONFIG
Every tunable number lives in scenarios.json under "tuning": smoke start/end factor 1.05/0.70, smoke descent seconds 40, air depletion seconds 12, refill ratio 0.17, fire radius start/end 1.0/1.8, fire spread seconds 60, fire core 0.5, countdown 3, assembly hold 3, timeout 180, pass score 70, hazard re-arm margin 0.15. No magic numbers in code.

# ARCHITECTURE RULES
- Namespace FireDrill. One responsibility per file. Suggested files: DrillManager (state machine), CalibrationController, RoomLayout (normalized -> world), SmokeLayer, FireHazard, AirModel (pure logic, no Unity API), AlarmAudio, Haptics, FpsMeter, DrillResultBuilder, UiText, DrillUI, ScenarioData, PlaceholderFactory, TouchInput, DrillLogger.
- Pure logic (DrillMath, AirModel, smoke height, scoring, normalized layout mapping, star rating) is covered by EditMode tests in Assets/Tests/EditMode. Required tests:
  - Score: nh=1, nw=1, t=150, t0=120 gives 65; nh=1, nw=0, t=150, t0=120 gives 75; t below t0 gives no time penalty; never below 0.
  - Layout mapping for a known S, E and (u,v) (include a case where f is not along +Z).
  - Smoke height factor at t=0, 40, 100 s = 1.05, 0.70, 0.70.
  - Air: full to empty in 12 s of exposure; refill rate is 1/6 of the loss rate; clamped to 0..1.
  - Stars thresholds 90/80/70 and PASS rule.
- Do not use deprecated APIs; use FindFirstObjectByType. No third-party packages. No internet assets unless added to CREDITS.md with license.
- Scenario 2 stays as data only (disabled in the UI).

# VERIFICATION YOU MUST DO
1. After each milestone run the batch compile check and fix every error and every warning you introduced:
   `"[UNITY_PATH]" -batchmode -nographics -quit -projectPath "[PROJECT_PATH]" -logFile -`
2. Run the EditMode tests: add `-runTests -testPlatform EditMode -testResults results.xml` and report exact pass/fail counts.
3. You cannot run the app on a phone. Do NOT claim device testing, and do NOT claim 60 fps was achieved. Instead write `docs/TEST_CHECKLIST.md` with step-by-step manual tests and expected results for an Android phone: plane detection, two-tap calibration in a small and a large room, layout scale, fire contact penalty, smoke layer lowering, air bar depletion and refill when crouching, vignette, bag trap, door B and assembly point, pass and fail paths, timeout, CSV log, quiz, and an FPS test (read the on-screen FPS for a full drill; target average >= 58, minimum >= 45; note device model).

# MILESTONES (commit each; stop and report after M3)
M1: asmdefs, Android build menu, FpsMeter and frame-rate setup, start/selection screens, two-tap calibration, normalized layout with placeholders, countdown, timer. Tests for layout mapping.
M2: fire (spread) and fire zone, hazard contacts, bag trap, exit and assembly point, score, result screen with action list, PASS/FAIL rules. Tests for score and stars.
M3: descending smoke layer, air bar, vignette, alarm, crackle, haptics, CSV logging, debrief integration, performance mode, README, CREDITS, TEST_CHECKLIST.md. Tests for smoke height and air.
STRETCH only if asked after M3: touch test on door B (vibrates and turns green when "cool"), path map on the result screen, visual polish, scenario 2, iOS build notes.

# OUT OF SCOPE
Multiplayer, networking, new scenarios, occlusion/LiDAR meshing, cloud saving, full Vietnamese translation.

# FINAL REPORT
List of files added and changed; compile and test results with exact counts; the tunable values and where to change them; known limitations and risks (for example camera-height drift when tracking is poor, ARCore plane detection speed on plain floors); everything you could not verify.
