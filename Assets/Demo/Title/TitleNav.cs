using System;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace SaveLayout.Demo
{
    /// <summary>
    /// Keyboard / gamepad navigation for title menus.
    /// </summary>
    public sealed class TitleNav : MonoBehaviour
    {
        public event Action MoveUp;
        public event Action MoveDown;
        public event Action MoveLeft;
        public event Action MoveRight;
        public event Action Submit;
        public event Action Cancel;

        float _stickCooldown;

        void Update()
        {
            if (_stickCooldown > 0f)
                _stickCooldown -= Time.unscaledDeltaTime;

            PollKeyboard();
            PollGamepad();
        }

        void PollKeyboard()
        {
#if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            if (kb == null)
                return;

            if (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame)
                MoveUp?.Invoke();
            if (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame)
                MoveDown?.Invoke();
            if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame)
                MoveLeft?.Invoke();
            if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame)
                MoveRight?.Invoke();
            if (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)
                Submit?.Invoke();
            if (kb.escapeKey.wasPressedThisFrame)
                Cancel?.Invoke();
#else
            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
                MoveUp?.Invoke();
            if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
                MoveDown?.Invoke();
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
                MoveLeft?.Invoke();
            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
                MoveRight?.Invoke();
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.KeypadEnter))
                Submit?.Invoke();
            if (Input.GetKeyDown(KeyCode.Escape))
                Cancel?.Invoke();
#endif
        }

        void PollGamepad()
        {
#if ENABLE_INPUT_SYSTEM
            var pad = Gamepad.current;
            if (pad == null)
                return;

            if (pad.dpad.up.wasPressedThisFrame)
                MoveUp?.Invoke();
            if (pad.dpad.down.wasPressedThisFrame)
                MoveDown?.Invoke();
            if (pad.dpad.left.wasPressedThisFrame)
                MoveLeft?.Invoke();
            if (pad.dpad.right.wasPressedThisFrame)
                MoveRight?.Invoke();

            if (_stickCooldown <= 0f)
            {
                var stick = pad.leftStick.ReadValue();
                const float dead = 0.55f;
                if (stick.y > dead)
                {
                    MoveUp?.Invoke();
                    _stickCooldown = 0.22f;
                }
                else if (stick.y < -dead)
                {
                    MoveDown?.Invoke();
                    _stickCooldown = 0.22f;
                }
                else if (stick.x < -dead)
                {
                    MoveLeft?.Invoke();
                    _stickCooldown = 0.22f;
                }
                else if (stick.x > dead)
                {
                    MoveRight?.Invoke();
                    _stickCooldown = 0.22f;
                }
            }

            if (pad.buttonSouth.wasPressedThisFrame)
                Submit?.Invoke();
            if (pad.buttonEast.wasPressedThisFrame)
                Cancel?.Invoke();
#endif
        }
    }
}
