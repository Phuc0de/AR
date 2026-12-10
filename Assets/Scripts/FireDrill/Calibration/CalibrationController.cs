using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace FireDrill
{
    /// <summary>Handles two-tap floor calibration (start S and exit end E) to build a room-scaled frame.</summary>
    public class CalibrationController
    {
        readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

        public Vector3 StartPoint { get; private set; }
        public Vector3 EndPoint { get; private set; }
        public Vector3 Forward { get; private set; }
        public Vector3 Right { get; private set; }
        public float RoomLength { get; private set; }
        public float StandingHeight { get; private set; }
        public float RadiusScale { get; private set; } = 1.0f;

        public void Reset()
        {
            StartPoint = Vector3.zero;
            EndPoint = Vector3.zero;
            Forward = Vector3.forward;
            Right = Vector3.right;
            RoomLength = 0f;
            StandingHeight = 1.6f;
            RadiusScale = 1.0f;
        }

        public bool TryRaycastFloor(Vector2 screenPosition, Camera cam, ARRaycastManager raycastManager, out Vector3 hitPoint)
        {
            hitPoint = Vector3.zero;
            if (cam == null) return false;

            if (raycastManager != null)
            {
                hits.Clear();
                if (raycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon | TrackableType.PlaneWithinBounds) && hits.Count > 0)
                {
                    hitPoint = hits[0].pose.position;
                    return true;
                }
                return false;
            }

            // Editor fallback when no AR device/plane is active.
            Ray ray = cam.ScreenPointToRay(screenPosition);
            var fallbackPlane = new Plane(Vector3.up, new Vector3(0f, cam.transform.position.y - 1.5f, 0f));
            if (fallbackPlane.Raycast(ray, out float enter))
            {
                hitPoint = ray.GetPoint(enter);
                return true;
            }
            return false;
        }

        public void SetStart(Vector3 startPoint, float cameraY, TuningConfig tuning)
        {
            StartPoint = startPoint;
            StandingHeight = Mathf.Clamp(cameraY - startPoint.y, tuning.minStandingHeight, tuning.maxStandingHeight);
        }

        public bool TrySetEnd(Vector3 endPoint, TuningConfig tuning, out string errorMessage)
        {
            errorMessage = null;
            if (!RoomLayout.ComputeFrame(StartPoint, endPoint, out Vector3 fwd, out Vector3 rgt, out float len))
            {
                errorMessage = UiText.CalibrationLengthInvalid;
                return false;
            }

            if (!RoomLayout.IsValidRoomLength(len, tuning.minRoomLength, tuning.maxRoomLength))
            {
                errorMessage = UiText.CalibrationLengthInvalid;
                return false;
            }

            EndPoint = endPoint;
            Forward = fwd;
            Right = rgt;
            RoomLength = len;
            RadiusScale = RoomLayout.RadiusScale(
                len,
                tuning.scaleReferenceLength,
                tuning.minRadiusScale,
                tuning.maxRadiusScale);
            return true;
        }
    }
}
