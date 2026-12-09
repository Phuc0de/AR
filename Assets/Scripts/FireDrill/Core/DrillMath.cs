using UnityEngine;

namespace FireDrill
{
    /// <summary>Pure math helpers for distance, scoring, star ratings, and smoke height factor.</summary>
    public static class DrillMath
    {
        public static float HorizontalDistance(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dz = a.z - b.z;
            return Mathf.Sqrt(dx * dx + dz * dz);
        }

        public static float Score(
            int hazardContacts,
            int wrongActions,
            float elapsedSeconds,
            float graceSeconds,
            float baseScore = 100f,
            float hazardPenalty = 10f,
            float wrongPenalty = 10f,
            float timePenaltyPerSecond = 0.5f)
        {
            float overtime = Mathf.Max(0f, elapsedSeconds - graceSeconds);
            float raw = baseScore - hazardPenalty * hazardContacts - wrongPenalty * wrongActions - timePenaltyPerSecond * overtime;
            return Mathf.Max(0f, raw);
        }

        public static bool IsPass(bool reachedAssemblyPoint, float score, float passScore = 70f)
        {
            return reachedAssemblyPoint && score >= passScore;
        }

        public static int Stars(
            float score,
            bool passed,
            float star3Threshold = 90f,
            float star2Threshold = 80f,
            float star1Threshold = 70f)
        {
            if (!passed) return 0;
            if (score >= star3Threshold) return 3;
            if (score >= star2Threshold) return 2;
            if (score >= star1Threshold) return 1;
            return 0;
        }

        public static float SmokeHeightFactor(
            float elapsedSeconds,
            float startFactor = 1.05f,
            float endFactor = 0.70f,
            float descentSeconds = 40f)
        {
            if (descentSeconds <= 0f) return endFactor;
            float alpha = Mathf.Clamp01(elapsedSeconds / descentSeconds);
            return Mathf.Lerp(startFactor, endFactor, alpha);
        }
    }
}
