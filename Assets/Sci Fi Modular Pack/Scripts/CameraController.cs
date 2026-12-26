using UnityEngine;

namespace ISS
{
    /// <summary>
    /// Controlador de navegação em primeira pessoa para o interior da estação.
    /// Desktop: WASD/setas para andar, mouse para olhar, Shift para capturar o mouse,
    /// Espaço para acelerar e Q/E para movimento vertical.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("Movimento")]
        [Range(0.5f, 12f)]
        public float Speed = 3.5f;

        [Range(1f, 5f)]
        public float SprintMultiplier = 1.8f;

        [Header("Olhar")]
        [Range(0.05f, 5f)]
        public float Sensitivity = 1.5f;

        [Range(30f, 89f)]
        public float VerticalLookLimit = 80f;

        [Header("Cursor")]
        public bool LockMouse;

        private float yaw;
        private float pitch;

        private void OnEnable()
        {
            Vector3 angles = transform.localEulerAngles;
            yaw = angles.y;
            pitch = NormalizeAngle(angles.x);
        }

        private void Update()
        {
            HandleCursor();
            HandleLook();
            HandleMovement();
        }

        private void HandleCursor()
        {
            // GetMouseButtonDown evita alternar o cursor repetidamente enquanto
            // o botão permanece pressionado.
            if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetMouseButtonDown(0))
                SetCursorLock(!LockMouse);
        }

        private void HandleLook()
        {
            if (!LockMouse)
                return;

            yaw += Input.GetAxis("Mouse X") * Sensitivity;
            pitch -= Input.GetAxis("Mouse Y") * Sensitivity;
            pitch = Mathf.Clamp(pitch, -VerticalLookLimit, VerticalLookLimit);

            transform.localRotation = Quaternion.Euler(pitch, yaw, 0f);
        }

        private void HandleMovement()
        {
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");
            float speed = Speed * (Input.GetKey(KeyCode.Space) ? SprintMultiplier : 1f);

            Vector3 direction = transform.right * horizontal + transform.forward * vertical;
            direction = Vector3.ClampMagnitude(direction, 1f);

            // Movimento no plano horizontal: olhar para cima/baixo não faz o
            // personagem afundar no piso ou subir involuntariamente.
            Vector3 planar = Vector3.ProjectOnPlane(direction, Vector3.up);
            transform.position += planar * speed * Time.deltaTime;

            float verticalMovement = 0f;
            if (Input.GetKey(KeyCode.E)) verticalMovement += 1f;
            if (Input.GetKey(KeyCode.Q)) verticalMovement -= 1f;
            if (verticalMovement != 0f)
                transform.position += Vector3.up * verticalMovement * speed * Time.deltaTime;
        }

        private void SetCursorLock(bool locked)
        {
            LockMouse = locked;
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        private void OnDisable()
        {
            SetCursorLock(false);
        }

        private static float NormalizeAngle(float angle)
        {
            if (angle > 180f) angle -= 360f;
            return angle;
        }
    }
}
