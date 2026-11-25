using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace TA5
{
    /// <summary>
    /// Caminata virtual para smartphone: joystick tactil = desplazarse, arrastrar a la derecha = mirar.
    /// En el Editor tambien funciona con teclado (WASD) y clic derecho si el Input Manager clasico esta activo.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class MobilePlayerController : MonoBehaviour
    {
        public Transform cameraTransform;
        public VirtualJoystick joystick;
        public LookPad lookPad;
        public float moveSpeed = 2.5f;       // velocidad moderada (m/s)
        public float lookSensitivity = 0.12f; // grados por pixel
        public float gravity = -9.81f;

        // Entrada tactil directa (no depende del EventSystem): izquierda = mover, derecha = mirar
        int moveTouchId = -1, lookTouchId = -1;
        Vector2 moveStart;

        CharacterController controller;
        float pitch;
        float velY;

        void Awake() { controller = GetComponent<CharacterController>(); }

        void Update()
        {
            Vector2 move = joystick != null ? joystick.Value : Vector2.zero;
            Vector2 look = lookPad != null ? lookPad.ConsumeDelta() : Vector2.zero;
#if ENABLE_LEGACY_INPUT_MANAGER
            move += new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
            if (Input.GetMouseButton(1))
                look += new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 8f;
#endif
#if ENABLE_INPUT_SYSTEM
            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) move.y += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) move.y -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) move.x += 1f;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) move.x -= 1f;
                if (kb.qKey.isPressed) look.x -= 6f;
                if (kb.eKey.isPressed) look.x += 6f;
            }
            Mouse ms = Mouse.current;
            if (ms != null && ms.rightButton.isPressed) look += ms.delta.ReadValue() * 0.5f;
#endif
#if ENABLE_INPUT_SYSTEM
            Vector2 touchLook;
            move += ReadTouches(out touchLook);
            look += touchLook;
#endif
            move = Vector2.ClampMagnitude(move, 1f);

            transform.Rotate(0f, look.x * lookSensitivity, 0f);
            pitch = Mathf.Clamp(pitch - look.y * lookSensitivity, -70f, 70f);
            if (cameraTransform != null) cameraTransform.localEulerAngles = new Vector3(pitch, 0f, 0f);

            if (controller.isGrounded && velY < 0f) velY = -2f;
            velY += gravity * Time.deltaTime;

            Vector3 dir = transform.right * move.x + transform.forward * move.y;
            controller.Move((dir * moveSpeed + Vector3.up * velY) * Time.deltaTime);
        }

#if ENABLE_INPUT_SYSTEM
        Vector2 ReadTouches(out Vector2 lookDelta)
        {
            lookDelta = Vector2.zero;
            Vector2 mv = Vector2.zero;
            Touchscreen ts = Touchscreen.current;
            if (ts == null) { moveTouchId = lookTouchId = -1; return mv; }

            bool moveAlive = false, lookAlive = false;
            float radiusPx = Screen.dpi > 0f ? Screen.dpi * 0.4f : 140f;   // ~1 cm

            for (int i = 0; i < ts.touches.Count; i++)
            {
                var t = ts.touches[i];
                if (!t.press.isPressed) continue;
                int id = t.touchId.ReadValue();
                Vector2 pos = t.position.ReadValue();
                bool began = t.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Began;

                if (began)
                {
                    if (pos.x < Screen.width * 0.5f && moveTouchId < 0) { moveTouchId = id; moveStart = pos; }
                    else if (pos.x >= Screen.width * 0.5f && lookTouchId < 0) { lookTouchId = id; }
                }

                if (id == moveTouchId)
                {
                    moveAlive = true;
                    mv = Vector2.ClampMagnitude((pos - moveStart) / radiusPx, 1f);
                    if (joystick != null && joystick.handle != null)
                        joystick.handle.anchoredPosition = mv * joystick.radius;
                }
                else if (id == lookTouchId)
                {
                    lookAlive = true;
                    lookDelta += t.delta.ReadValue();
                }
            }

            if (!moveAlive)
            {
                if (moveTouchId >= 0 && joystick != null && joystick.handle != null && joystick.Value == Vector2.zero)
                    joystick.handle.anchoredPosition = Vector2.zero;
                moveTouchId = -1;
            }
            if (!lookAlive) lookTouchId = -1;
            return mv;
        }
#endif
    }
}
