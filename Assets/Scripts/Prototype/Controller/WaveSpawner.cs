using Roguelite.Prototype.Domain;
using UnityEngine;

namespace Roguelite.Prototype
{
    public sealed class WaveSpawner : MonoBehaviour
    {
        [SerializeField] private float baseSpawnInterval = 1.15f;
        [SerializeField] private float minSpawnInterval = 0.32f;
        [SerializeField] private int maxActiveEnemies = 80;

        private float _spawnTimer;

        public void Configure(float baseInterval, float minInterval, int maxEnemies)
        {
            baseSpawnInterval = baseInterval;
            minSpawnInterval = minInterval;
            maxActiveEnemies = maxEnemies;
            _spawnTimer = 0f;
        }

        private void Start()
        {
            // Spawn a small opening wave so action begins immediately
            for (int i = 0; i < 4; i++)
            {
                SpawnSingleEnemy(0f);
            }
        }

        private void Update()
        {
            if (GameManager.Instance == null || GameManager.Instance.IsGameOver)
            {
                return;
            }

            if (PlayerController.Instance == null)
            {
                return;
            }

            float elapsed = GameManager.Instance.ElapsedTime;
            float currentInterval = WaveFormula.ComputeSpawnInterval(baseSpawnInterval, minSpawnInterval, elapsed);

            _spawnTimer -= Time.deltaTime;
            if (_spawnTimer <= 0f)
            {
                _spawnTimer = currentInterval;
                int batchCount = WaveFormula.ComputeBatchCount(elapsed);
                for (int i = 0; i < batchCount; i++)
                {
                    if (EnemyController.ActiveEnemies.Count >= maxActiveEnemies)
                    {
                        break;
                    }

                    SpawnSingleEnemy(elapsed);
                }
            }
        }

        private void SpawnSingleEnemy(float elapsedSeconds)
        {
            PlayerController player = PlayerController.Instance;
            if (player == null)
            {
                return;
            }

            float angle = Random.Range(0f, Mathf.PI * 2f);
            float spawnRadius = Random.Range(10.5f, 13.5f);
            Vector3 offset = new Vector3(Mathf.Cos(angle) * spawnRadius, Mathf.Sin(angle) * spawnRadius, 0f);
            Vector3 spawnPos = player.transform.position + offset;

            float chargerChance = WaveFormula.ComputeChargerChance(elapsedSeconds);
            EnemyKind kind = Random.value < chargerChance ? EnemyKind.Charger : EnemyKind.Chaser;
            float difficultyScale = WaveFormula.ComputeDifficultyScale(elapsedSeconds);

            EnemyController.Spawn(kind, spawnPos, difficultyScale);
        }
    }
}
