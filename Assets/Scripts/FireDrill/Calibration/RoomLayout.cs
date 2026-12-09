using UnityEngine;

namespace FireDrill
{
    /// <summary>Converts normalized room coordinates (u right, v forward) into world positions.</summary>
    public static class RoomLayout
    {
        public static bool ComputeFrame(
            Vector3 startPoint,
            Vector3 endPoint,
            out Vector3 forward,
            out Vector3 right,
            out float length)
        {
            Vector3 delta = endPoint - startPoint;
            delta.y = 0f;
            length = delta.magnitude;

            if (length < 0.001f)
            {
                forward = Vector3.forward;
                right = Vector3.right;
                return false;
            }

            forward = delta / length;
            right = Vector3.Cross(Vector3.up, forward).normalized;
            return true;
        }

        public static bool IsValidRoomLength(float length, float minLength = 3.0f, float maxLength = 8.0f)
        {
            return length >= minLength && length <= maxLength;
        }

        public static float RadiusScale(
            float length,
            float referenceLength = 5.0f,
            float minScale = 0.7f,
            float maxScale = 1.4f)
        {
            if (referenceLength <= 0f) return 1.0f;
            return Mathf.Clamp(length / referenceLength, minScale, maxScale);
        }

        public static Vector3 NormalizedToWorld(
            Vector3 startPoint,
            Vector3 right,
            Vector3 forward,
            float length,
            float u,
            float v)
        {
            Vector3 world = startPoint + right * (u * length) + forward * (v * length);
            world.y = startPoint.y;
            return world;
        }

        public static Vector3 ItemToWorld(
            Vector3 startPoint,
            Vector3 right,
            Vector3 forward,
            float length,
            ScenarioItemData item)
        {
            Vector3 world = NormalizedToWorld(startPoint, right, forward, length, item.u, item.v);
            if (Mathf.Abs(item.extraForwardMeters) > 0.0001f)
            {
                world += forward * item.extraForwardMeters;
                world.y = startPoint.y;
            }
            return world;
        }
    }
}
