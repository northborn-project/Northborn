using NaughtyAttributes;
using UnityEngine;

namespace TheNorth
{
    public class PlayerCameraController : MonoBehaviour
    {
        [field: Header("Camera Settings")]
        [field: SerializeField] public bool CanLook { get; private set; } = true;
        [field: SerializeField, ShowIf(nameof(CanLook))] public CinemachineCameraTarget CameraPivot { get; private set; }
        [field: SerializeField, ShowIf(nameof(CanLook))] public Transform PlayerTransform { get; private set; }
        [field: SerializeField, ShowIf(nameof(CanLook)), Range(0.1f, 10f)] public float MouseSensitivity { get; private set; } = 1f;
        [field: SerializeField, ShowIf(nameof(CanLook)), MinMaxSlider(-90, 90)] public Vector2Int VerticalFov { get; private set; } = new Vector2Int(-90, 90);
        [field: SerializeField, ShowIf(nameof(CanLook)), MinMaxSlider(-90, 90)] public Vector2Int HorizontalFov { get; private set; } = new Vector2Int(-90, 90);

        [field: Header("Dynamic Parameters")]
        [field: SerializeField, Foldout("Dynamic Parameters"), ReadOnly] public float CameraPitch { get; private set; }
        [field: SerializeField, Foldout("Dynamic Parameters"), ReadOnly] public float CameraYaw { get; private set; }
        
        InputHandler _inputHandler;

        void Start()
        {
            // Автоматически находим компоненты если не назначены
            if (CameraPivot == null)
                CameraPivot = GetComponentInChildren<CinemachineCameraTarget>();

            if (PlayerTransform == null)
                PlayerTransform = transform;
        }

        // Инициализация контроллера камеры
        public void Initialize(Transform playerTransform, InputHandler inputHandler)
        {
            PlayerTransform = playerTransform;
            _inputHandler = inputHandler;

            if (CameraPivot == null)
            {
                CameraPivot = GetComponentInChildren<CinemachineCameraTarget>();
            }

            // Сохраняем начальное вращение камеры
            if (CameraPivot != null)
            {
                Vector3 initialEuler = CameraPivot.transform.localEulerAngles;
                CameraPitch = initialEuler.x;
                CameraYaw = playerTransform.eulerAngles.y;
            }
        }

        void Update()
        {
            if (!CanLook || _inputHandler == null || _inputHandler.Player == null)
                return;
                
            UpdateCameraRotation(_inputHandler.Player.CachedLookValue);
        }

        public void UpdateCameraRotation(Vector2 lookInput)
        {
            if (!CanLook || CameraPivot == null) return;

            // Применяем чувствительность мыши
            Vector2 scaledInput = lookInput * MouseSensitivity * Time.deltaTime;

            // Обновляем углы камеры
            CameraPitch -= scaledInput.y; // Уже инвертировано в Input System
            CameraPitch = Mathf.Clamp(CameraPitch, VerticalFov.x, VerticalFov.y);

            CameraYaw += scaledInput.x;

            // Применяем вращение
            CameraPivot.transform.localRotation = Quaternion.Euler(CameraPitch, 0f, 0f);

            if (PlayerTransform != null)
            {
                PlayerTransform.rotation = Quaternion.Euler(0f, CameraYaw, 0f);
            }
        }

        public void SetCameraPivotLocalPosition(Vector3 localPosition)
        {
            if (CameraPivot != null)
            {
                CameraPivot.transform.localPosition = localPosition;
            }
        }

        public Vector3 GetCameraPivotLocalPosition()
        {
            return CameraPivot != null ? CameraPivot.transform.localPosition : Vector3.zero;
        }

        public void SetCanLook(bool canLook)
        {
            CanLook = canLook;
        }

        public void SetVerticalFovLimits(int min, int max)
        {
            VerticalFov = new Vector2Int(min, max);
            CameraPitch = Mathf.Clamp(CameraPitch, min, max);
        }

        public void ResetCameraRotation()
        {
            CameraPitch = 0f;
            CameraYaw = PlayerTransform != null ? PlayerTransform.eulerAngles.y : 0f;
        }

        #if UNITY_EDITOR
        /// Визуализация для отладки в редакторе
        private void OnDrawGizmosSelected()
        {
            if (CameraPivot != null && PlayerTransform != null)
            {
                Gizmos.color = Color.blue;
                Gizmos.DrawLine(PlayerTransform.position, CameraPivot.transform.position);
                Gizmos.DrawWireSphere(CameraPivot.transform.position, 0.1f);
            }
        }
        #endif
    }
}
