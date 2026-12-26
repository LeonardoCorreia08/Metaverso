using UnityEngine;

namespace ISS
{
    /// <summary>
    /// Controle em primeira pessoa para caminhar pelo interior da estação.
    /// Desktop: WASD/setas para andar, mouse para olhar, Shift para capturar o mouse
    /// e Espaço para correr. A cápsula usa colisões para evitar atravessar paredes.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraController : MonoBehaviour
    {
        [Header("Movimento")]
        [Range(0.5f, 8f)]
        public float Speed = 3.5f;

        [Range(1f, 3f)]
        public float SprintMultiplier = 1.7f;

        [Range(0f, 30f)]
        public float Gravity = 18f;

        [Header("Olhar")]
        [Range(0.05f, 5f)]
        public float Sensitivity = 1.5f;

        [Range(30f, 89f)]
        public float VerticalLookLimit = 80f;

        [Header("Cursor")]
        public bool LockMouse;

        private CharacterController character;
        private float yaw;
        private float pitch;
        private float verticalVelocity;

        private void Awake()
        {
            character = GetComponent<CharacterController>();
            if (character == null)
                character = gameObject.AddComponent<CharacterController>();

            // A câmera existente fica aproximadamente na altura dos olhos.
            // O centro da cápsula é deslocado para baixo para que a base fique
            // alinhada ao piso sem alterar a posição original da câmera.
            character.height = 1.5f;
            character.radius = 0.24f;
            character.center = new Vector3(0f, -0.74f, 0f);
            character.slopeLimit = 45f;
            character.stepOffset = 0.25f;
            character.skinWidth = 0.04f;
            character.minMoveDistance = 0.001f;
            character.detectCollisions = true;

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
            float forward = Input.GetAxisRaw("Vertical");
            float speed = Speed * (Input.GetKey(KeyCode.Space) ? SprintMultiplier : 1f);

            Quaternion heading = Quaternion.Euler(0f, yaw, 0f);
            Vector3 direction = heading * new Vector3(horizontal, 0f, forward);
            direction = Vector3.ClampMagnitude(direction, 1f);

            if (character.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;
            else
                verticalVelocity -= Gravity * Time.deltaTime;

            Vector3 motion = direction * speed;
            motion.y = verticalVelocity;
            character.Move(motion * Time.deltaTime);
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
