using UnityEngine;

namespace FireDrill
{
    /// <summary>Rate-limited haptic feedback wrapper (at most once per second).</summary>
    public static class Haptics
    {
        static float lastVibrateTime = -10f;

        public static void Reset()
        {
            lastVibrateTime = -10f;
        }

        public static void Trigger(float unscaledTime)
        {
            if (unscaledTime - lastVibrateTime < 1.0f) return;
            lastVibrateTime = unscaledTime;
#if UNITY_ANDROID || UNITY_IOS
            Handheld.Vibrate();
#endif
        }
    }
}
