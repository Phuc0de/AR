using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace FireDrill
{
    /// <summary>Main state machine orchestrating start, scenario select, calibration, countdown, drill, and result.</summary>
    public class DrillManager : MonoBehaviour
    {
        public enum DrillState
        {
            Start,
            ScenarioSelect,
            ScanFloor,
            CalibrateStart,
            CalibrateEnd,
            Countdown,
            Drill,
            Result,
            Debrief,
            QuizResult
        }

        [Header("Configuration")]
        public TextAsset scenariosJsonAsset;

        [Header("Scene References (auto-discovered if omitted)")]
        public Camera arCamera;
        public ARRaycastManager raycastManager;
        public ARPlaneManager planeManager;
        public DrillUI drillUi;
        public FpsMeter fpsMeter;
        public PlaceholderFactory placeholderFactory;
        public AlarmAudio alarmAudio;

        ScenarioDatabase database;
        ScenarioDefinition activeScenario;
        readonly CalibrationController calibration = new CalibrationController();
        readonly List<Vector2> learnerPath = new List<Vector2>();

        DrillState state = DrillState.Start;
        GameObject spawnedRoot;
        FireHazard fireHazard;
        SmokeLayer smokeLayer;
        AirModel airModel;
        BagTrap bagTrap;
        ExitZone exitZone;

        DrillResultData lastResult;
        bool csvWrittenForRun;
        int quizIndex;
        int quizCorrect;
        readonly List<DebriefQuestionData> shuffledQuestions = new List<DebriefQuestionData>();
        int currentCorrectShuffledIndex;

        float countdownTimer;
        int lastCountdownWhole = -1;
        float drillElapsed;
        float pathSampleTimer;
        int lastTimerWhole = -1;
        string cachedTimerText = "00:00";
        string currentHint = UiText.DrillStartedHint;
        int hazardContacts;
        int wrongActions;
        bool touchedFire;

        void Awake()
        {
            database = ScenarioLoader.Load(scenariosJsonAsset);

            if (arCamera == null) arCamera = Camera.main != null ? Camera.main : FindAnyObjectByType<Camera>();
            if (raycastManager == null) raycastManager = FindAnyObjectByType<ARRaycastManager>();
            if (planeManager == null) planeManager = FindAnyObjectByType<ARPlaneManager>();

            if (fpsMeter == null)
            {
                fpsMeter = GetComponent<FpsMeter>();
                if (fpsMeter == null) fpsMeter = gameObject.AddComponent<FpsMeter>();
            }

            if (placeholderFactory == null)
            {
                placeholderFactory = GetComponent<PlaceholderFactory>();
                if (placeholderFactory == null) placeholderFactory = gameObject.AddComponent<PlaceholderFactory>();
            }

            if (drillUi == null)
            {
                drillUi = GetComponent<DrillUI>();
                if (drillUi == null) drillUi = gameObject.AddComponent<DrillUI>();
            }

            if (alarmAudio == null)
            {
                alarmAudio = GetComponent<AlarmAudio>();
                if (alarmAudio == null) alarmAudio = gameObject.AddComponent<AlarmAudio>();
            }

            fpsMeter.OnPerformanceDrop += HandlePerformanceDrop;

            drillUi.OnStartClicked += HandleStartClicked;
            drillUi.OnScenarioSelected += HandleScenarioSelected;
            drillUi.OnBackClicked += HandleBackToStart;
            drillUi.OnQuitDrillClicked += HandleQuitDrill;
            drillUi.OnTryAgainClicked += HandleTryAgain;
            drillUi.OnHomeClicked += HandleHomeFromResult;
            drillUi.OnDebriefClicked += HandleStartDebrief;
            drillUi.OnDebriefOptionClicked += HandleDebriefOptionSelected;
        }

        void Start()
        {
            EnterStart();
        }

        void Update()
        {
            fpsMeter.Tick(Time.unscaledDeltaTime, state == DrillState.Drill, drillElapsed);

            switch (state)
            {
                case DrillState.ScanFloor:
                    if (planeManager == null || planeManager.trackables.count > 0)
                    {
                        EnterCalibrateStart();
                    }
                    break;

                case DrillState.CalibrateStart:
                    HandleCalibrateStartTap();
                    break;

                case DrillState.CalibrateEnd:
                    HandleCalibrateEndTap();
                    break;

                case DrillState.Countdown:
                    UpdateCountdown(Time.deltaTime);
                    break;

                case DrillState.Drill:
                    UpdateDrill(Time.deltaTime);
                    break;
            }
        }

        void HandleStartClicked()
        {
            state = DrillState.ScenarioSelect;
            drillUi.ShowScenarioSelect(database.scenarios);
        }

        void HandleBackToStart()
        {
            EnterStart();
        }

        void HandleQuitDrill()
        {
            if (alarmAudio != null) alarmAudio.StopDrillAudio();
            CleanupSpawned();
            EnterStart();
        }

        void HandleHomeFromResult()
        {
            EnsureCsvLogged(0, 0);
            EnterStart();
        }

        void HandleTryAgain()
        {
            EnsureCsvLogged(0, 0);
            if (activeScenario == null)
            {
                EnterStart();
                return;
            }

            CleanupSpawned();
            calibration.Reset();
            spawnedRoot = new GameObject("DrillWorldRoot");
            if (planeManager == null || planeManager.trackables.count > 0)
            {
                EnterCalibrateStart();
            }
            else
            {
                state = DrillState.ScanFloor;
                drillUi.ShowScanFloor();
            }
        }

        void HandlePerformanceDrop(int level)
        {
            if (fireHazard != null) fireHazard.ReduceEmission(0.5f);
            if (smokeLayer != null) smokeLayer.ReduceEmission(0.5f);
            currentHint = UiText.PerformanceModeNotice;
        }

        void HandleStartDebrief()
        {
            if (database.debriefQuestions == null || database.debriefQuestions.Length == 0)
            {
                EnsureCsvLogged(0, 0);
                drillUi.ShowQuizResult(0, 0);
                state = DrillState.QuizResult;
                return;
            }

            shuffledQuestions.Clear();
            shuffledQuestions.AddRange(database.debriefQuestions);
            quizIndex = 0;
            quizCorrect = 0;
            state = DrillState.Debrief;
            ShowCurrentDebriefQuestion();
        }

        void ShowCurrentDebriefQuestion()
        {
            DebriefQuestionData q = shuffledQuestions[quizIndex];
            int count = q.options != null ? q.options.Length : 0;
            var indices = new int[count];
            for (int i = 0; i < count; i++) indices[i] = i;

            for (int i = count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                int tmp = indices[i];
                indices[i] = indices[j];
                indices[j] = tmp;
            }

            var shuffledOpts = new string[count];
            currentCorrectShuffledIndex = 0;
            for (int i = 0; i < count; i++)
            {
                shuffledOpts[i] = q.options[indices[i]];
                if (indices[i] == q.correctIndex)
                {
                    currentCorrectShuffledIndex = i;
                }
            }

            drillUi.ShowDebriefQuestion(quizIndex, shuffledQuestions.Count, q.question, shuffledOpts);
        }

        void HandleDebriefOptionSelected(int optionIndex)
        {
            if (state != DrillState.Debrief) return;

            if (optionIndex == currentCorrectShuffledIndex)
            {
                quizCorrect++;
            }

            quizIndex++;
            if (quizIndex < shuffledQuestions.Count)
            {
                ShowCurrentDebriefQuestion();
            }
            else
            {
                EnsureCsvLogged(quizCorrect, shuffledQuestions.Count);
                state = DrillState.QuizResult;
                drillUi.ShowQuizResult(quizCorrect, shuffledQuestions.Count);
            }
        }

        void EnsureCsvLogged(int qCorrect, int qTotal)
        {
            if (csvWrittenForRun || lastResult == null || activeScenario == null) return;
            csvWrittenForRun = true;
            DrillLogger.Append(activeScenario.id, lastResult, qCorrect, qTotal);
        }

        void EnterStart()
        {
            CleanupSpawned();
            calibration.Reset();
            state = DrillState.Start;
            drillUi.ShowStart();
        }

        void HandleScenarioSelected(int index)
        {
            if (database.scenarios == null || index < 0 || index >= database.scenarios.Length) return;
            activeScenario = database.scenarios[index];
            CleanupSpawned();
            calibration.Reset();
            spawnedRoot = new GameObject("DrillWorldRoot");

            if (planeManager == null || planeManager.trackables.count > 0)
            {
                EnterCalibrateStart();
            }
            else
            {
                state = DrillState.ScanFloor;
                drillUi.ShowScanFloor();
            }
        }

        void EnterCalibrateStart()
        {
            state = DrillState.CalibrateStart;
            drillUi.ShowCalibration(UiText.CalibrateStartInstruction, string.Empty);
        }

        void HandleCalibrateStartTap()
        {
            if (!TouchInput.Begin(out Vector2 tapPos) || TouchInput.IsPointerOverUi()) return;

            if (!calibration.TryRaycastFloor(tapPos, arCamera, raycastManager, out Vector3 hitPoint))
            {
                drillUi.ShowCalibration(UiText.CalibrateStartInstruction, UiText.CalibrationNoFloor);
                return;
            }

            float camY = arCamera != null ? arCamera.transform.position.y : hitPoint.y + 1.6f;
            calibration.SetStart(hitPoint, camY, database.tuning);
            placeholderFactory.CreateCalibrationMarker("Marker_S", hitPoint, Color.cyan, spawnedRoot.transform);

            state = DrillState.CalibrateEnd;
            drillUi.ShowCalibration(UiText.CalibrateEndInstruction, string.Empty);
        }

        void HandleCalibrateEndTap()
        {
            if (!TouchInput.Begin(out Vector2 tapPos) || TouchInput.IsPointerOverUi()) return;

            if (!calibration.TryRaycastFloor(tapPos, arCamera, raycastManager, out Vector3 hitPoint))
            {
                drillUi.ShowCalibration(UiText.CalibrateEndInstruction, UiText.CalibrationNoFloor);
                return;
            }

            if (!calibration.TrySetEnd(hitPoint, database.tuning, out string error))
            {
                drillUi.ShowCalibration(UiText.CalibrateEndInstruction, error);
                return;
            }

            placeholderFactory.CreateCalibrationMarker("Marker_E", hitPoint, Color.green, spawnedRoot.transform);
            SpawnScenarioLayout();
            BeginCountdown();
        }

        void SpawnScenarioLayout()
        {
            if (activeScenario == null || activeScenario.items == null) return;

            fireHazard = null;
            bagTrap = null;
            exitZone = null;

            Vector3 doorBPos = Vector3.zero;
            float doorBRadius = 0.8f;
            Vector3 assemblyPos = Vector3.zero;
            float assemblyRadius = 0.8f;
            bool hasDoorB = false;
            bool hasAssembly = false;

            for (int i = 0; i < activeScenario.items.Length; i++)
            {
                ScenarioItemData item = activeScenario.items[i];
                Vector3 worldPos = RoomLayout.ItemToWorld(
                    calibration.StartPoint,
                    calibration.Right,
                    calibration.Forward,
                    calibration.RoomLength,
                    item);
                GameObject spawned = placeholderFactory.SpawnScenarioItem(
                    item,
                    worldPos,
                    calibration.Forward,
                    calibration.RadiusScale,
                    spawnedRoot.transform);

                if (item.kind == "Fire")
                {
                    ParticleSystem firePs = FireHazard.CreateProceduralFireParticles(
                        spawnedRoot.transform,
                        worldPos,
                        placeholderFactory.GetSoftParticleTexture());
                    fireHazard = new FireHazard(
                        worldPos,
                        calibration.RadiusScale,
                        database.tuning,
                        spawned != null ? spawned.transform : null,
                        firePs);
                }
                else if (item.kind == "Bag")
                {
                    bagTrap = new BagTrap(
                        worldPos,
                        item.radius,
                        calibration.RadiusScale,
                        database.tuning.hazardRearmMargin);
                }
                else if (item.kind == "Exit")
                {
                    doorBPos = worldPos;
                    doorBRadius = item.radius;
                    hasDoorB = true;
                }
                else if (item.kind == "AssemblyPoint")
                {
                    assemblyPos = worldPos;
                    assemblyRadius = item.radius;
                    hasAssembly = true;
                }
            }

            if (hasDoorB && hasAssembly)
            {
                Transform ring = ExitZone.CreateProgressRing(spawnedRoot.transform, assemblyPos);
                exitZone = new ExitZone(
                    doorBPos,
                    doorBRadius,
                    assemblyPos,
                    assemblyRadius,
                    calibration.RadiusScale,
                    database.tuning.assemblyHoldSeconds,
                    ring);
            }

            Vector3 roomCenter = (calibration.StartPoint + calibration.EndPoint) * 0.5f;
            smokeLayer = new SmokeLayer(
                spawnedRoot.transform,
                roomCenter,
                calibration.Forward,
                calibration.RoomLength,
                calibration.StartPoint.y,
                calibration.StandingHeight,
                database.tuning,
                placeholderFactory.GetSoftParticleTexture());

            airModel = new AirModel(database.tuning.airDepletionSeconds, database.tuning.airRefillRatio);
        }

        void BeginCountdown()
        {
            state = DrillState.Countdown;
            countdownTimer = database.tuning.countdownSeconds;
            lastCountdownWhole = -1;
            UpdateCountdown(0f);
        }

        void UpdateCountdown(float dt)
        {
            countdownTimer -= dt;
            if (countdownTimer <= 0f)
            {
                BeginDrill();
                return;
            }

            int whole = Mathf.CeilToInt(countdownTimer);
            if (whole != lastCountdownWhole)
            {
                lastCountdownWhole = whole;
                drillUi.ShowCountdown(whole);
            }
        }

        void BeginDrill()
        {
            state = DrillState.Drill;
            drillElapsed = 0f;
            pathSampleTimer = 0f;
            lastTimerWhole = -1;
            hazardContacts = 0;
            wrongActions = 0;
            touchedFire = false;
            lastResult = null;
            csvWrittenForRun = false;
            learnerPath.Clear();
            if (airModel != null) airModel.Reset();
            Haptics.Reset();
            currentHint = UiText.DrillStartedHint;
            fpsMeter.ResetDrillStats();
            if (alarmAudio != null) alarmAudio.StartDrillAudio();
            UpdateTimerCache();
            drillUi.ShowDrillHud(cachedTimerText, currentHint, fpsMeter.CachedLabel, 1.0f);
        }

        void UpdateDrill(float dt)
        {
            drillElapsed += dt;
            Vector3 camPos = arCamera != null ? arCamera.transform.position : calibration.StartPoint;

            pathSampleTimer += dt;
            if (pathSampleTimer >= database.tuning.pathSampleInterval)
            {
                pathSampleTimer = 0f;
                learnerPath.Add(new Vector2(camPos.x, camPos.z));
            }

            bool breathingSmoke = false;
            if (smokeLayer != null && airModel != null)
            {
                smokeLayer.Update(drillElapsed);
                breathingSmoke = smokeLayer.IsBreathingSmoke(camPos.y);
                airModel.Update(breathingSmoke, dt);

                if (breathingSmoke)
                {
                    currentHint = UiText.HintStayLow;
                }

                if (airModel.IsDepleted)
                {
                    Haptics.Trigger(Time.unscaledTime);
                    FinishDrill(false, UiText.FailSmoke);
                    return;
                }
            }

            float distToFire = fireHazard != null ? DrillMath.HorizontalDistance(camPos, fireHazard.Center) : 10f;
            if (alarmAudio != null)
            {
                alarmAudio.UpdateDrillAudio(distToFire, breathingSmoke, dt);
            }

            if (fireHazard != null)
            {
                fireHazard.UpdateSpread(drillElapsed);
                if (fireHazard.CheckLearner(camPos, out bool burnedInCore, out bool enteredFireZone))
                {
                    if (burnedInCore)
                    {
                        Haptics.Trigger(Time.unscaledTime);
                        FinishDrill(false, UiText.FailBurned);
                        return;
                    }

                    if (enteredFireZone)
                    {
                        hazardContacts++;
                        touchedFire = true;
                        currentHint = UiText.WarningNearFire;
                        Haptics.Trigger(Time.unscaledTime);
                        drillUi.TriggerRedFlash();
                    }
                }
            }

            if (bagTrap != null && bagTrap.CheckLearner(camPos))
            {
                hazardContacts++;
                currentHint = UiText.WarningBagTrap;
                Haptics.Trigger(Time.unscaledTime);
            }

            if (exitZone != null)
            {
                bool insideAssembly = exitZone.Update(camPos, dt, out bool justReachedDoorB, out bool completedAssembly);
                if (justReachedDoorB)
                {
                    currentHint = UiText.HintGoToAssembly;
                }
                else if (insideAssembly)
                {
                    currentHint = UiText.HintHoldAssembly;
                }

                if (completedAssembly)
                {
                    if (!exitZone.ReachedDoorB)
                    {
                        wrongActions++;
                    }
                    FinishDrill(true, string.Empty);
                    return;
                }
            }

            if (drillElapsed >= database.tuning.timeoutSeconds)
            {
                Haptics.Trigger(Time.unscaledTime);
                FinishDrill(false, UiText.FailTimeout);
                return;
            }

            UpdateTimerCache();
            float currentAir = airModel != null ? airModel.Air : 1.0f;
            drillUi.ShowDrillHud(cachedTimerText, currentHint, fpsMeter.CachedLabel, currentAir);
        }

        void FinishDrill(bool reachedAssemblyPoint, string failReason)
        {
            if (alarmAudio != null) alarmAudio.StopDrillAudio();
            state = DrillState.Result;
            lastResult = DrillResultBuilder.Build(
                reachedAssemblyPoint,
                failReason,
                drillElapsed,
                hazardContacts,
                wrongActions,
                bagTrap != null && bagTrap.TriggeredOnce,
                touchedFire,
                exitZone != null && exitZone.ReachedDoorB,
                airModel == null || !airModel.EverBreathedSmoke,
                airModel != null ? airModel.MinAir : 1.0f,
                fpsMeter.AverageDrillFps,
                fpsMeter.MinDrillFps,
                database.tuning);

            CleanupSpawned();
            drillUi.ShowResult(lastResult);
        }

        void UpdateTimerCache()
        {
            int whole = Mathf.FloorToInt(drillElapsed);
            if (whole == lastTimerWhole) return;
            lastTimerWhole = whole;
            int mins = whole / 60;
            int secs = whole % 60;
            cachedTimerText = mins.ToString("00") + ":" + secs.ToString("00");
        }

        void CleanupSpawned()
        {
            fireHazard = null;
            smokeLayer = null;
            airModel = null;
            bagTrap = null;
            exitZone = null;
            if (spawnedRoot != null)
            {
                Destroy(spawnedRoot);
                spawnedRoot = null;
            }
        }
    }
}
