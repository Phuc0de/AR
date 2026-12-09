# Fire and Emergency Safety Drill (AR) - project skeleton

Copy the folders below into the root of the existing Unity project (AR Mobile template, URP, AR Foundation 6).
Android is built and tested first; iOS comes later.

```
Assets/
  Scripts/FireDrill/
    Core/          game state machine, DrillManager, scoring, result builder (pure logic kept Unity-free)
    Calibration/   floor scan, two-tap calibration, normalized RoomLayout
    Hazards/       FireHazard, SmokeLayer, AirModel, bag trap
    Audio/         procedural alarm and crackle
    UI/            UiText (all strings), screens built from code, safe area
    Data/          ScenarioData classes + JSON loader
    Platform/      TouchInput, Haptics, FpsMeter, quality settings
  Editor/          AndroidBuildSettings, AndroidBuild menu, scene builder
  Tests/EditMode/  Unity Test Framework tests (pure logic)
  Data/            scenarios.json
  Prefabs/ Materials/ Textures/ Audio/ Fonts/ Scenes/
docs/              TEST_CHECKLIST.md, ANTIGRAVITY_PROMPT.md, reference_prototype/ (old prototype, .txt, not compiled)
CREDITS.md
```
`docs/reference_prototype` holds a first action-based prototype (walk, crouch, tap, hold) as reference only.
