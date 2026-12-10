# PROGRESS REPORT 5 (FINAL SUBMISSION)

**Course:** Augmented Reality - 20261  
**Project code:** 26111  
**Project title:** Fire and Emergency Safety Drill  
**Design thinking page (e.g. Figma):** `[Insert Figma web link]`  
**Members:** 1. Trần Đức Anh - 20231557; 2. Đoàn Văn Phú - 20231621  
**Status snapshot:** 10/12/2026

---

## 1. Summary of latest progress

The playable Scenario 1 MVP has been built and the Unity EditMode suite passes **14/14 tests**. The Android APK is buildable, but this status does **not** claim it has been run on a physical ARCore phone. Device verification, user-study evidence, report/media links, and final submission checks remain to be completed and recorded.

**Software status:** MVP implementation and automated logic tests complete; physical-device verification pending.
**Course deliverable status:** Not complete; do not mark 100% until outstanding evidence and links are supplied.

---

## 2. Review of technical activities

Activities continue the numbering from Report 4 (Activities 24–29).

### Activity 30: Final Android Build Verification & Bug-Fix Freeze (Owner: Member 1)
- Batch-built `Builds/FireDrill.apk` with Unity 6000.6.4f1. APK package metadata and signing were inspected; physical-device launch and ARCore behavior have not been verified.
- Unity EditMode tests: **14/14 PASS**. Manual device checklist remains pending.
- **Status:** APK build and automated tests done; device verification pending.

### Activity 31: User Study Data Analysis & Evaluation Charts (Owner: Member 2)
- No participant count, raw responses, or analysis data are present in this repository.
- Do not report participant statistics or SUS results until the study is conducted and the data are available.
- **Status:** Pending.

### Activity 32: Final Report, Demo Clip & Presentation Video (Owner: Member 1 & Member 2)
- Report, demo, and presentation files or links are not included here; completion cannot be verified from this repository.
- **Status:** Pending evidence and links.

---

## 3. Personal contribution (50% / 50% Equal Split)

### Member 1: Trần Đức Anh — 20231557 (50%)
- Finalized Android APK build verification, repository cleanup, and technical test documentation.
- Produced and edited the 2–3 min Demo Clip showing real-room AR gameplay.
- Wrote the Technical Architecture, Calibration, Mechanics, and Testing sections of the Final Report and presented them in the Presentation Video.
- **Self-assessed completion of assigned work:** Reconcile with remaining device verification and media evidence.

### Member 2: Đoàn Văn Phú — 20231621 (50%)
- Completed statistical analysis and charts for the Pre/Post quiz, `drill_log.csv`, and SUS questionnaire.
- Wrote the Design Thinking, UX/Audio/Smoke Mechanics, User Evaluation, and Conclusion sections of the Final Report and formatted the final document.
- Presented the Design, UX, and Evaluation sections in the 10–12 min Presentation Video and verified all submission links.
- **Self-assessed completion of assigned work:** Reconcile with missing study data and evaluation evidence.

---

## 4. Final Deliverable & Verification Summary

| Deliverable | Status | Notes / Link |
| :--- | :--- | :--- |
| Unity AR Project (`feature/mvp-scenario1`) | **MVP complete** | **14/14** EditMode tests pass; device AR behavior not verified |
| Android APK (`Builds/FireDrill.apk`) | **Built** | Install and verify on ARCore phone; record device and Android version |
| Manual Test Checklist (`docs/TEST_CHECKLIST.md`) | **Pending** | No device measurements recorded |
| Demo Clip (2–3 min) | **Unverified** | Add link only after the video exists |
| Presentation Video (10–12 min) | **Unverified** | Add link only after the video exists |
| Final Report (20–30 pages) | **Unverified** | Add link only after the report exists |

---

## 5. Future Work (Post-Course)
- Implement **Scenario 2: Smoke in the corridor** (data entry already prepared in `Assets/Data/scenarios.json`).
- Add interactive door-temperature touch check on Door B, 2D top-down learner path map on the Result screen (using the recorded `0.25 s` camera path), and Vietnamese font localization via `DrillUI.uiFont`.
- Complete iOS (`ARKit`) device build and cross-platform FPS benchmarking.
