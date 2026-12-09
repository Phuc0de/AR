using System;

namespace FireDrill
{
    /// <summary>Pure-C# breathable air model (no Unity API) for smoke exposure and crouch recovery.</summary>
    public class AirModel
    {
        readonly float depletionSeconds;
        readonly float refillRatio;

        public float Air { get; private set; } = 1.0f;
        public float MinAir { get; private set; } = 1.0f;
        public bool EverBreathedSmoke { get; private set; }
        public bool IsDepleted => Air <= 0f;

        public AirModel(float depletionSeconds = 12f, float refillRatio = 1f / 6f)
        {
            this.depletionSeconds = depletionSeconds > 0f ? depletionSeconds : 12f;
            this.refillRatio = refillRatio > 0f ? refillRatio : (1f / 6f);
        }

        public void Reset()
        {
            Air = 1.0f;
            MinAir = 1.0f;
            EverBreathedSmoke = false;
        }

        public void Update(bool breathingSmoke, float dt)
        {
            if (dt <= 0f) return;

            float lossRate = 1.0f / depletionSeconds;
            if (breathingSmoke)
            {
                EverBreathedSmoke = true;
                Air = Math.Max(0f, Air - lossRate * dt);
                if (Air < MinAir) MinAir = Air;
            }
            else
            {
                float refillRate = lossRate * refillRatio;
                Air = Math.Min(1.0f, Air + refillRate * dt);
            }
        }
    }
}
