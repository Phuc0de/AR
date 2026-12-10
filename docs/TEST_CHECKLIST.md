# Manual Test Checklist (Android ARCore)

Record for each test run:
- **Device Model:** `____________________`
- **Android Version:** `____________________`
- **Tester / Date:** `____________________`

---

## 1. Plane Detection & Two-Tap Calibration
- [ ] **1.1 Launch & Flow:** Open app -> tap **Start** -> select **Scenario 1: Fire in the classroom** (verify Scenario 2 is disabled with **Coming soon**).
  - *Expected:* Transitions to **Scan the Floor** prompt; once ARCore detects a floor plane, transitions to Calibration step 1 (`S`).
- [ ] **1.2 Invalid Room Length:** Tap `S`, then tap `E` less than `3.0 m` away (or more than `8.0 m` away).
  - *Expected:* Error message `"Distance between S and E must be 3.0 to 8.0 m. Tap E again."` appears; tapping `E` again at a valid distance succeeds.
- [ ] **1.3 Small Room Calibration (~3.5 m):** Stand at `S`, tap floor, walk ~3.5 m, tap `E`.
  - *Expected:* Cyan marker at `S`, green marker at `E`, countdown `3-2-1` starts, scenario objects spawn scaled down (`clamp(L/5, 0.7, 1.4)`).
- [ ] **1.4 Large Room Calibration (~6.5 m):** Repeat in a ~6.5 m space.
  - *Expected:* Layout stretches proportionally along `S -> E`; hazards and exit radii scale up (clamped at `1.4x`).
- [ ] **1.5 UI Tap Guard:** While calibrating, tap the instruction panel rather than the floor.
  - *Expected:* No calibration marker is placed and calibration does not advance.

## 2. Hazards, Smoke & Core Mechanics
- [ ] **2.1 Bag Trap:** Walk into the backpack zone `(0.06, 0.06)`.
  - *Expected:* Message `"Do not waste time on belongings"`, haptic pulse, `-10` score penalty. Leaving by `> 0.15 m` and re-entering triggers another `-10` penalty.
- [ ] **2.2 Fire Zone Contact:** Approach Door A fire `(-0.40, 0.40)` without entering the `0.5 m` core.
  - *Expected:* Red screen flash, haptic pulse, message `"Do not go near the fire"`, `-10` penalty. Fire radius visibly expands over `60 s`.
- [ ] **2.3 Fire Core Burn (FAIL):** Walk into the inner `0.5 m` core of the fire.
  - *Expected:* Immediate **FAIL** screen with reason `"Burned"`, haptic pulse, **Try again** button works.
- [ ] **2.4 Descending Smoke Layer & Vignette:** Stand upright for `40 s` while watching the gray smoke plane.
  - *Expected:* Smoke plane lowers from `1.05 * H` to `0.70 * H`. When camera is above the smoke plane, hint `"Stay low under the smoke"` shows, **AIR** bar drops (empty in `12 s`), dark vignette fades in, and cough sound plays periodically.
- [ ] **2.5 Crouch Air Refill:** Crouch so phone camera is below the gray smoke plane.
  - *Expected:* **AIR** bar refills slowly (`1/6` of depletion rate), vignette fades back out.
- [ ] **2.6 Smoke Inhalation (FAIL):** Stay standing above the smoke plane until **AIR** reaches `0%`.
  - *Expected:* Immediate **FAIL** screen with reason `"Smoke inhalation"`.

## 3. Exit, Assembly Point, Result, Quiz & CSV
- [ ] **3.1 Door B & Assembly Point (PASS):** Walk to Door B `(0.0, 1.0)` (green `EXIT` sign), then walk `1.5 m` past it into the green assembly circle and hold for `3 s`.
  - *Expected:* Door B shows `"Go to the assembly point"`; standing in the assembly circle grows the yellow progress ring for `3 s`, then shows **PASS** with score, stars (`3` if `>=90`, `2` if `>=80`, `1` if `>=70`), action checklist, and **Debrief / Try again / Home** buttons.
- [ ] **3.2 Assembly Without Door B (FAIL):** Reach and hold at the assembly point without entering Door B's zone.
  - *Expected:* **FAIL** with reason `"Did not evacuate through Door B"`; score includes one wrong-action penalty, shown in the result breakdown.
- [ ] **3.3 Timeout (FAIL):** Wait in the room for `180 s` without finishing.
  - *Expected:* Drill ends as **FAIL** with reason `"Time is up"`.
- [ ] **3.4 Debrief Quiz:** Tap **Debrief** on Result screen and answer all 8 questions.
  - *Expected:* Options are shuffled; after question 8, Quiz Result shows `correct / 8` with **Play again** and **Home**.
- [ ] **3.5 CSV Log:** Pull `drill_log.csv` from `Application.persistentDataPath` (`adb shell run-as com.firedrill.ar cat files/drill_log.csv`).
  - *Expected:* UTF-8 CSV row appended with `time,scenario,result,seconds,score,hazard_contacts,min_air,stars,fps_avg,fps_min,quiz_correct,quiz_total`.

## 4. Performance & FPS Test
- [ ] **4.1 Full Drill FPS:** Read the bottom-left FPS counter throughout a complete drill and check `fps_avg` / `fps_min` on the Result screen.
  - *Target:* Average FPS `>= 58`, Minimum FPS `>= 45`.
  - *Recorded Result:* Avg `____` FPS, Min `____` FPS, Pass/Fail: `____`
