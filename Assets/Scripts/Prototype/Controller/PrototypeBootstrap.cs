using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace Roguelite.Prototype
{
    public sealed class PrototypeBootstrap : MonoBehaviour
    {
        private Transform _groundContainer;
        private Transform _playerTransform;
        private const float TileWorldSize = 2f; // 32px / 16 PPU

        private void Start()
        {
            EnemyController.ActiveEnemies.Clear();

            GameManager gm = GetComponent<GameManager>();
            if (gm == null)
            {
                gm = gameObject.AddComponent<GameManager>();
            }

            EnsureEventSystem();
            PlayerController player = EnsurePlayer();
            _playerTransform = player.transform;
            EnsureCamera(_playerTransform);
            BuildGroundGrid();

            if (GetComponent<WaveSpawner>() == null)
            {
                gameObject.AddComponent<WaveSpawner>();
            }

            var hudGo = new GameObject("PrototypeHUD");
            PrototypeHUD hud = hudGo.AddComponent<PrototypeHUD>();
            hud.Initialize(gm, player);
        }

        private void LateUpdate()
        {
            if (_groundContainer == null || _playerTransform == null)
            {
                return;
            }

            // Snap infinite tiled floor grid to player's tile cell
            float snapX = Mathf.Floor(_playerTransform.position.x / TileWorldSize) * TileWorldSize;
            float snapY = Mathf.Floor(_playerTransform.position.y / TileWorldSize) * TileWorldSize;
            _groundContainer.position = new Vector3(snapX, snapY, 1f);
        }

        private static PlayerController EnsurePlayer()
        {
            PlayerController existing = FindFirstObjectByType<PlayerController>();
            if (existing != null)
            {
                return existing;
            }

            var playerGo = new GameObject("Player");
            playerGo.transform.position = Vector3.zero;
            return playerGo.AddComponent<PlayerController>();
        }

        private static void EnsureCamera(Transform followTarget)
        {
            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                mainCam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
            }

            PixelCameraController camController = mainCam.GetComponent<PixelCameraController>();
            if (camController == null)
            {
                camController = mainCam.gameObject.AddComponent<PixelCameraController>();
            }

            camController.ConfigurePixelPerfect(followTarget);
        }

        private static void EnsureEventSystem()
        {
            EventSystem existing = FindFirstObjectByType<EventSystem>();
            if (existing != null)
            {
                if (existing.GetComponent<InputSystemUIInputModule>() == null)
                {
                    existing.gameObject.AddComponent<InputSystemUIInputModule>();
                }

                return;
            }

            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();
        }

        private void BuildGroundGrid()
        {
            var container = new GameObject("GroundGrid");
            _groundContainer = container.transform;
            Sprite tileSprite = PixelSpriteFactory.GetGroundTileSprite();
            Material mat = PixelSpriteFactory.UnlitSpriteMaterial;

            const int halfExtentX = 11;
            const int halfExtentY = 7;

            for (int y = -halfExtentY; y <= halfExtentY; y++)
            {
                for (int x = -halfExtentX; x <= halfExtentX; x++)
                {
                    var tile = new GameObject($"Tile_{x}_{y}");
                    tile.transform.SetParent(_groundContainer, false);
                    tile.transform.localPosition = new Vector3(x * TileWorldSize, y * TileWorldSize, 0f);

                    SpriteRenderer sr = tile.AddComponent<SpriteRenderer>();
                    sr.sprite = tileSprite;
                    sr.material = mat;
                    sr.sortingOrder = -100;
                }
            }
        }
    }
}
