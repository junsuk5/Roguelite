using Roguelite.Prototype.Common;
using Roguelite.Prototype.Domain;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Roguelite.Prototype
{
    public sealed class PixelCameraController : MonoBehaviour
    {
        public const int DefaultRefWidth = 480;
        public const int DefaultRefHeight = 270;

        [SerializeField] private Transform target;
        [SerializeField] private float followSharpness = 12f;
        [SerializeField] private float shakeDecay = 18f;

        private Camera _camera;
        private PixelPerfectCamera _pixelPerfectCamera;
        private Vector3 _basePosition;
        private float _shakeIntensity;

        public static PixelCameraController Instance { get; private set; }

        public void ConfigurePixelPerfect(Transform followTarget)
        {
            target = followTarget;
            ApplyPixelPerfectSettings();
        }

        public void AddShake(float intensity)
        {
            _shakeIntensity = Mathf.Max(_shakeIntensity, intensity);
        }

        private void Awake()
        {
            Instance = this;
            _camera = GetComponent<Camera>();
            _basePosition = transform.position;
            ApplyPixelPerfectSettings();
        }

        private void OnEnable()
        {
            GameEventBus.Subscribe<CameraShakeRequestedEvent>(HandleCameraShakeRequested);
        }

        private void OnDisable()
        {
            GameEventBus.Unsubscribe<CameraShakeRequestedEvent>(HandleCameraShakeRequested);
        }

        private void HandleCameraShakeRequested(CameraShakeRequestedEvent evt)
        {
            AddShake(evt.Intensity);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void ApplyPixelPerfectSettings()
        {
            if (_camera == null)
            {
                _camera = GetComponent<Camera>();
            }

            if (_camera == null)
            {
                return;
            }

            _camera.orthographic = true;
            _camera.orthographicSize = (DefaultRefHeight * 0.5f) / PixelSpriteFactory.PixelsPerUnit;
            _camera.allowHDR = false;
            _camera.allowMSAA = false;
            _camera.allowDynamicResolution = false;
            _camera.backgroundColor = new Color(0.07f, 0.08f, 0.12f, 1f);

            QualitySettings.antiAliasing = 0;
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;

            _pixelPerfectCamera = GetComponent<PixelPerfectCamera>();
            if (_pixelPerfectCamera == null)
            {
                _pixelPerfectCamera = gameObject.AddComponent<PixelPerfectCamera>();
            }

            _pixelPerfectCamera.assetsPPU = PixelSpriteFactory.PixelsPerUnit;
            _pixelPerfectCamera.refResolutionX = DefaultRefWidth;
            _pixelPerfectCamera.refResolutionY = DefaultRefHeight;
            _pixelPerfectCamera.gridSnapping = PixelPerfectCamera.GridSnapping.PixelSnapping;
            _pixelPerfectCamera.cropFrame = PixelPerfectCamera.CropFrame.Windowbox;
        }

        private void LateUpdate()
        {
            if (target != null)
            {
                Vector3 desired = new Vector3(target.position.x, target.position.y, -10f);
                float t = 1f - Mathf.Exp(-followSharpness * Time.unscaledDeltaTime);
                _basePosition = Vector3.Lerp(_basePosition, desired, t);
            }

            Vector3 shakeOffset = Vector3.zero;
            if (_shakeIntensity > 0.001f)
            {
                Vector2 random = Random.insideUnitCircle * _shakeIntensity;
                shakeOffset = new Vector3(random.x, random.y, 0f);
                _shakeIntensity = Mathf.MoveTowards(_shakeIntensity, 0f, shakeDecay * Time.unscaledDeltaTime);
            }

            Vector3 finalPos = _basePosition + shakeOffset;
            finalPos.z = -10f;

            if (_pixelPerfectCamera != null)
            {
                finalPos = _pixelPerfectCamera.RoundToPixel(finalPos);
                finalPos.z = -10f;
            }

            transform.position = finalPos;
        }
    }
}
