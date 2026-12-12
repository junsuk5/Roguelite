using Roguelite.Prototype.Domain;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Roguelite.Prototype
{
    public sealed class InputSystemPlayerInput : IPlayerInput
    {
        public Vector2 Move
        {
            get
            {
                Keyboard kb = Keyboard.current;
                if (kb == null)
                {
                    return Vector2.zero;
                }

                Vector2 move = Vector2.zero;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) move.y += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) move.y -= 1f;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) move.x -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) move.x += 1f;
                return move.sqrMagnitude > 0.01f ? move.normalized : Vector2.zero;
            }
        }

        public bool DashPressed
        {
            get
            {
                Keyboard kb = Keyboard.current;
                return kb != null && (kb.spaceKey.wasPressedThisFrame || kb.leftShiftKey.wasPressedThisFrame);
            }
        }

        public bool KeyboardFinisherPressed
        {
            get
            {
                Keyboard kb = Keyboard.current;
                return kb != null && (kb.jKey.wasPressedThisFrame || kb.eKey.wasPressedThisFrame);
            }
        }

        public bool MouseFinisherPressed
        {
            get
            {
                Mouse mouse = Mouse.current;
                if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
                {
                    return false;
                }

                bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                return !overUi;
            }
        }

        public bool TryGetMouseAimWorldPosition(Camera camera, out Vector3 worldPos)
        {
            if (Mouse.current != null && camera != null)
            {
                Vector2 screenPos = Mouse.current.position.ReadValue();
                worldPos = camera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, -camera.transform.position.z));
                return true;
            }

            worldPos = Vector3.zero;
            return false;
        }
    }
}
