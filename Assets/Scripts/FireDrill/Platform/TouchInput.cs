using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace FireDrill
{
    /// <summary>Touch and mouse input wrapper guarded for the active Unity Input backend.</summary>
    public static class TouchInput
    {
        public static bool Begin(out Vector2 position)
        {
            position = default;
#if ENABLE_INPUT_SYSTEM
            var touchscreen = Touchscreen.current;
            if (touchscreen != null && touchscreen.primaryTouch.press.wasPressedThisFrame)
            {
                position = touchscreen.primaryTouch.position.ReadValue();
                return true;
            }

            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                position = mouse.position.ReadValue();
                return true;
            }
#else
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            {
                position = Input.GetTouch(0).position;
                return true;
            }

            if (Input.GetMouseButtonDown(0))
            {
                position = Input.mousePosition;
                return true;
            }
#endif
            return false;
        }

        public static bool IsPointerOverUi()
        {
            var es = EventSystem.current;
            if (es == null) return false;
#if ENABLE_INPUT_SYSTEM
            var touchscreen = Touchscreen.current;
            if (touchscreen != null && touchscreen.primaryTouch.press.isPressed)
            {
                return es.IsPointerOverGameObject(touchscreen.primaryTouch.touchId.ReadValue());
            }
#endif
            return es.IsPointerOverGameObject();
        }
    }
}
