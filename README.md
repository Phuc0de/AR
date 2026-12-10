# Fire and Emergency Safety Drill (AR)

University AR course project MVP (**Scenario 1: Fire in the classroom**) built on Unity `6000.6.4f1`, URP, AR Foundation `6.6.2`, ARCore `6.6.2`, and the New Input System.

This is an English-language educational simulation, not an operational fire-safety system. It models one simplified classroom scenario; it does not detect real obstacles, verify actual exits, or reproduce fire/smoke physics. Use only in a clear, supervised area, and never during a real emergency. The Android APK still needs on-device ARCore and performance verification before it can be described as device-tested.

## Project Structure

```
Assets/
  Scripts/FireDrill/
    Core/          DrillManager (state machine), DrillMath, DrillResultBuilder, PlaceholderFactory
    Calibration/   CalibrationController, RoomLayout (normalized -> world)
    Hazards/       FireHazard, SmokeLayer, AirModel (pure C#), BagTrap, ExitZone
    Audio/         AlarmAudio (procedural alarm, fire crackle, cough)
    UI/            UiText (English strings), DrillUI (runtime uGUI + safe area + vignette)
    Data/          ScenarioData, ScenarioLoader, DrillLogger (CSV)
    Platform/      TouchInput, Haptics, FpsMeter
  Editor/          AndroidBuildMenu, SceneBuilderMenu
  Tests/EditMode/  Unity Test Framework tests
  Data/            scenarios.json (all tunable parameters and debrief questions)
  Scenes/          FireDrillAR.unity
docs/              TEST_CHECKLIST.md, reference_prototype/
CREDITS.md
```

## Setup and Android Build

1. Open the project in Unity `6000.6.4f1`.
2. The checked-in `Assets/Scenes/FireDrillAR.unity` is already configured as the build scene. **Setup AR Drill Scene** recreates that scene; back it up first if you have made manual scene changes.
3. Run **Fire Drill > Android > Apply build settings** (IL2CPP, ARM64, minimum API 26, OpenGLES3, Portrait, Optimized Frame Pacing, `com.firedrill.ar`, and required shaders).
4. Run **Fire Drill > Android > Build APK** to output `Builds/FireDrill.apk`. This project also exposes `FireDrill.Editor.AndroidBuildMenu.BuildApkForBatchmode` for unattended Unity builds.
5. Install the APK on an ARCore-supported Android phone and complete [the manual test checklist](docs/TEST_CHECKLIST.md). An APK build alone does not verify camera permission, plane detection, tracking stability, or frame rate.

## Current MVP scope

- One playable scenario: fire in a classroom, with a second scenario intentionally disabled.
- Floor-plane scan and two-tap room calibration; the drill assumes a clear, supervised play area and does not map room boundaries or obstacles.
- English UI and debrief quiz.
- EditMode tests cover pure logic and result calculations; physical-device AR testing is still required.

## Mobile URP Asset Checklist (Check by Hand)

Before building for an Android phone, verify these 4 settings on your active URP Asset in `ProjectSettings/Graphics` and `Quality`:
1. **HDR**: **Off**
2. **MSAA**: **Off** (or **2x** max)
3. **Shadows**: **Off** (Main Light & Additional Lights shadows disabled)
4. **Render Scale**: **1.0**
