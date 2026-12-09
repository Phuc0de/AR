using UnityEngine;

namespace FireDrill
{
    /// <summary>Re-armable trap zone around personal belongings (bag).</summary>
    public class BagTrap
    {
        readonly Vector3 center;
        readonly float radius;
        readonly float rearmMargin;
        bool armed = true;

        public bool TriggeredOnce { get; private set; }

        public BagTrap(Vector3 center, float baseRadius, float radiusScale, float rearmMargin)
        {
            this.center = center;
            radius = baseRadius * radiusScale;
            this.rearmMargin = rearmMargin;
        }

        public bool CheckLearner(Vector3 cameraPosition)
        {
            float dist = DrillMath.HorizontalDistance(cameraPosition, center);
            if (armed && dist < radius)
            {
                armed = false;
                TriggeredOnce = true;
                return true;
            }

            if (!armed && dist > radius + rearmMargin)
            {
                armed = true;
            }

            return false;
        }
    }
}
