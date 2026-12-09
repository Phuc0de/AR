# Fire and Emergency Safety Drill (AR)

University AR course project MVP (**Scenario 1: Fire in the classroom**) built on Unity `6000.6.4f1`, URP, AR Foundation `6.6.2`, ARCore `6.6.2`, and the New Input System.

## Project Structure

```
Assets/
  Scripts/FireDrill/
    Core/          DrillManager (state machine), DrillMath, DrillResultBuilder, PlaceholderFactory
    Calibration/   CalibrationController, RoomLayout (normalized -> world)
    Hazards/       FireHazard, SmokeLayer, AirModel (pure C#), BagTrap, ExitZone
    Audio/         AlarmAudio (procedural alarm, fire crackle, cough)
    UI/            UiText (all English strings), DrillUI (runtime uGUI + safe area + vignette)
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
2. Run **Fire Drill > Setup AR Drill Scene** to generate/update `Assets/Scenes/FireDrillAR.unity`.
3. Run **Fire Drill > Android > Apply build settings** (configures IL2CPP, ARM64, OpenGLES3, Portrait, Optimized Frame Pacing, `com.firedrill.ar`, and Always Included Shaders).
4. Run **Fire Drill > Android > Build APK** to output `Builds/FireDrill.apk`.

## Mobile URP Asset Checklist (Check by Hand)

Before building for an Android phone, verify these 4 settings on your active URP Asset in `ProjectSettings/Graphics` and `Quality`:
1. **HDR**: **Off**
2. **MSAA**: **Off** (or **2x** max)
3. **Shadows**: **Off** (Main Light & Additional Lights shadows disabled)
4. **Render Scale**: **1.0**
