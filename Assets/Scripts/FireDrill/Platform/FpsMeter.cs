using System;
using UnityEngine;

namespace FireDrill
{
    /// <summary>Tracks smoothed FPS, drill average/minimum FPS, and triggers performance mode if FPS stays low.</summary>
    public class FpsMeter : MonoBehaviour
    {
        const float LowFpsThreshold = 50f;
        const float LowFpsDurationSeconds = 3f;
        const float DrillWarmupSeconds = 2f;
        const int MaxReductionSteps = 2;

        float smoothedFps = 60f;
        float displayTimer;
        float drillSum;
        int drillSamples;
        float drillMin = 999f;
        float lowFpsTimer;
        int perfLevel;

        public string CachedLabel { get; private set; } = "FPS 60";
        public float SmoothedFps => smoothedFps;
        public float AverageDrillFps => drillSamples > 0 ? drillSum / drillSamples : smoothedFps;
        public float MinDrillFps => drillSamples > 0 ? drillMin : smoothedFps;
        public int PerformanceLevel => perfLevel;

        public event Action<int> OnPerformanceDrop;

        void Awake()
        {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        public void ResetDrillStats()
        {
            drillSum = 0f;
            drillSamples = 0;
            drillMin = 999f;
            lowFpsTimer = 0f;
            perfLevel = 0;
        }

        public void Tick(float unscaledDeltaTime, bool inDrill, float drillElapsedSeconds)
        {
            if (unscaledDeltaTime <= 0f) return;

            float instant = 1f / unscaledDeltaTime;
            smoothedFps = Mathf.Lerp(smoothedFps, instant, 0.05f);

            displayTimer -= unscaledDeltaTime;
            if (displayTimer <= 0f)
            {
                displayTimer = 0.5f;
                CachedLabel = "FPS " + Mathf.RoundToInt(smoothedFps);
            }

            if (!inDrill) return;

            if (drillElapsedSeconds > DrillWarmupSeconds)
            {
                drillSum += smoothedFps;
                drillSamples++;
                if (smoothedFps < drillMin)
                {
                    drillMin = smoothedFps;
                }
            }

            if (smoothedFps < LowFpsThreshold)
            {
                lowFpsTimer += unscaledDeltaTime;
                if (lowFpsTimer >= LowFpsDurationSeconds && perfLevel < MaxReductionSteps)
                {
                    perfLevel++;
                    lowFpsTimer = 0f;
                    OnPerformanceDrop?.Invoke(perfLevel);
                }
            }
            else
            {
                lowFpsTimer = 0f;
            }
        }
    }
}
