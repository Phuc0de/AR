using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace FireDrill
{
    /// <summary>Main state machine orchestrating start, scenario select, calibration, countdown, and drill.</summary>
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
            Drill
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

        ScenarioDatabase database;
        ScenarioDefinition activeScenario;
        readonly CalibrationController calibration = new CalibrationController();

        DrillState state = DrillState.Start;
        GameObject spawnedRoot;
        float countdownTimer;
        int lastCountdownWhole = -1;
        float drillElapsed;
        int lastTimerWhole = -1;
        string cachedTimerText = "00:00";
        string currentHint = UiText.DrillStartedHint;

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

            drillUi.OnStartClicked += HandleStartClicked;
            drillUi.OnScenarioSelected += HandleScenarioSelected;
            drillUi.OnBackClicked += HandleBackToStart;
            drillUi.OnQuitDrillClicked += HandleQuitDrill;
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
            CleanupSpawned();
            EnterStart();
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

            for (int i = 0; i < activeScenario.items.Length; i++)
            {
                ScenarioItemData item = activeScenario.items[i];
                Vector3 worldPos = RoomLayout.ItemToWorld(
                    calibration.StartPoint,
                    calibration.Right,
                    calibration.Forward,
                    calibration.RoomLength,
                    item);
                placeholderFactory.SpawnScenarioItem(
                    item,
                    worldPos,
                    calibration.Forward,
                    calibration.RadiusScale,
                    spawnedRoot.transform);
            }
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
            lastTimerWhole = -1;
            currentHint = UiText.DrillStartedHint;
            fpsMeter.ResetDrillStats();
            UpdateTimerCache();
            drillUi.ShowDrillHud(cachedTimerText, currentHint, fpsMeter.CachedLabel);
        }

        void UpdateDrill(float dt)
        {
            drillElapsed += dt;
            UpdateTimerCache();
            drillUi.ShowDrillHud(cachedTimerText, currentHint, fpsMeter.CachedLabel);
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
            if (spawnedRoot != null)
            {
                Destroy(spawnedRoot);
                spawnedRoot = null;
            }
        }
    }
}
