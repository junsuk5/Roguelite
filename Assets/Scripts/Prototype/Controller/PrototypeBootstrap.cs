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
        private const int PatternSize = 4;
        private const float PatternWorldSize = TileWorldSize * PatternSize;

        // 타일 변형 배치. PatternSize x PatternSize 칸마다 반복된다.
        private static readonly int[] GroundPattern =
        {
            0, 1, 0, 3,
            2, 0, 0, 1,
            0, 3, 1, 0,
            1, 0, 2, 0
        };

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

            // 플레이어를 따라가되, 패턴 주기 단위로 옮겨야 무늬가 바뀌어 보이지 않는다.
            float snapX = Mathf.Floor(_playerTransform.position.x / PatternWorldSize) * PatternWorldSize;
            float snapY = Mathf.Floor(_playerTransform.position.y / PatternWorldSize) * PatternWorldSize;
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
            Material mat = PixelSpriteFactory.UnlitSpriteMaterial;

            // 화면 절반 크기에 패턴 한 주기만큼의 여유를 더한 범위
            const int halfExtentX = 13;
            const int halfExtentY = 9;

            for (int y = -halfExtentY; y <= halfExtentY; y++)
            {
                for (int x = -halfExtentX; x <= halfExtentX; x++)
                {
                    var tile = new GameObject($"Tile_{x}_{y}");
                    tile.transform.SetParent(_groundContainer, false);
                    tile.transform.localPosition = new Vector3(x * TileWorldSize, y * TileWorldSize, 0f);

                    SpriteRenderer sr = tile.AddComponent<SpriteRenderer>();
                    int column = (x + halfExtentX) % PatternSize;
                    int row = (y + halfExtentY) % PatternSize;
                    sr.sprite = PixelSpriteFactory.GetGroundTileSprite(GroundPattern[row * PatternSize + column]);
                    sr.material = mat;
                    sr.sortingOrder = -100;
                }
            }
        }
    }
}
