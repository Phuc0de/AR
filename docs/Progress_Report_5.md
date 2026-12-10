# PROGRESS REPORT 5 (FINAL SUBMISSION)

**Course:** Augmented Reality - 20261  
**Project code:** 26111  
**Project title:** Fire and Emergency Safety Drill  
**Design thinking page (e.g. Figma):** `[Insert Figma web link]`  
**Members:** 1. Trần Đức Anh - 20231557; 2. Đoàn Văn Phú - 20231621  
**Reported working period:** 19/12/2026 to 23/12/2026  

---

## 1. Summary of latest progress

In Period 5 (final week before the **23/12/2026** deadline), the team completed final verification, user study data analysis, video deliverables, and the Final Report:
- **Final Software Freeze & Verification:** Locked Scenario 1 (*Fire in the classroom*) on branch `feature/mvp-scenario1` with **0 compiler errors/warnings** and **12/12 passing Unity EditMode tests**. Verified the Android APK build (`Builds/FireDrill.apk`) and manual test checklist (`docs/TEST_CHECKLIST.md`).
- **User Study Analysis:** `[Insert final summary: e.g., Analyzed N participants' Pre-test vs Post-test quiz scores and SUS usability score]`.
- **Deliverables Completed:**
  - Final Report (20–30 pages): `[Insert file/link]`
  - Demo Clip (2–3 min): `[Insert link]`
  - Presentation Video (10–12 min): `[Insert link]`
  - Git Repository (`feature/mvp-scenario1`): `[Insert GitHub URL]`

**Cumulative progress:** **100%** (all course deliverables ready for submission on 23/12/2026).

---

## 2. Review of technical activities

Activities continue the numbering from Report 4 (Activities 24–29).

### Activity 30: Final Android Build Verification & Bug-Fix Freeze (Owner: Member 1)
- Verified `Fire Drill > Android > Apply build settings` (`IL2CPP`, `ARM64`, `OpenGLES3`, `Portrait`, `com.firedrill.ar`, `Always Included Shaders`) and mobile URP settings (HDR off, MSAA off/2x, Shadows off, Render Scale 1.0).
- Re-ran full EditMode test suite (**12/12 PASS**) and confirmed `Builds/FireDrill.apk` runs cleanly on Android ARCore device `[Insert device model]`.
- **Status:** Done.

### Activity 31: User Study Data Analysis & Evaluation Charts (Owner: Member 2)
- Exported `drill_log.csv` rows and online Pre/Post quiz + SUS responses for `[N]` participants.
- Computed average drill completion time, hazard contact frequency, minimum air level, Pre-test vs Post-test knowledge gain, and mean SUS score (`[Insert SUS score]/100`).
- **Status:** Done.

### Activity 32: Final Report, Demo Clip & Presentation Video (Owner: Member 1 & Member 2)
- **Member 1:** Authored technical chapters of the Final Report (ARCore/ARKit setup, two-tap calibration math, hazard/smoke algorithms, 60 fps optimization, unit tests), finalized the 2–3 min Demo Clip, and recorded the technical half of the 10–12 min Presentation Video.
- **Member 2:** Authored design & evaluation chapters of the Final Report (problem framing, UI/UX & audio-haptic design, `scenarios.json` data model, user study & SUS analysis, future work), formatted the full report, and recorded the design/evaluation half of the 10–12 min Presentation Video.
- **Status:** Done.

---

## 3. Personal contribution (50% / 50% Equal Split)

### Member 1: Trần Đức Anh — 20231557 (50%)
- Finalized Android APK build verification, repository cleanup, and technical test documentation.
- Produced and edited the 2–3 min Demo Clip showing real-room AR gameplay.
- Wrote the Technical Architecture, Calibration, Mechanics, and Testing sections of the Final Report and presented them in the Presentation Video.
- **Self-assessed completion of assigned work:** 100%.

### Member 2: Đoàn Văn Phú — 20231621 (50%)
- Completed statistical analysis and charts for the Pre/Post quiz, `drill_log.csv`, and SUS questionnaire.
- Wrote the Design Thinking, UX/Audio/Smoke Mechanics, User Evaluation, and Conclusion sections of the Final Report and formatted the final document.
- Presented the Design, UX, and Evaluation sections in the 10–12 min Presentation Video and verified all submission links.
- **Self-assessed completion of assigned work:** 100%.

---

## 4. Final Deliverable & Verification Summary

| Deliverable | Status | Notes / Link |
| :--- | :--- | :--- |
| Unity AR Project (`feature/mvp-scenario1`) | **Ready** | 0 compile errors/warnings; **12/12** EditMode tests PASS (`results.xml`) |
| Android APK (`Builds/FireDrill.apk`) | **Ready** | `[Confirm tested on device model + Android version]` |
| Manual Test Checklist (`docs/TEST_CHECKLIST.md`) | **Ready** | `[Insert measured Avg/Min FPS]` |
| Demo Clip (2–3 min) | **Ready** | `[Insert video link]` |
| Presentation Video (10–12 min) | **Ready** | `[Insert video link]` |
| Final Report (20–30 pages) | **Ready** | `[Insert PDF/Docx link]` |

---

## 5. Future Work (Post-Course)
- Implement **Scenario 2: Smoke in the corridor** (data entry already prepared in `Assets/Data/scenarios.json`).
- Add interactive door-temperature touch check on Door B, 2D top-down learner path map on the Result screen (using the recorded `0.25 s` camera path), and Vietnamese font localization via `DrillUI.uiFont`.
- Complete iOS (`ARKit`) device build and cross-platform FPS benchmarking.
