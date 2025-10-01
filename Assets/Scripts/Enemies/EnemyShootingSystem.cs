// Enemies/EnemyShootingManager.cs
using UnityEngine;
using System.Collections;
using SpaceInvaders.Managers;

namespace SpaceInvaders.Enemies
{
    public class EnemyShootingManager : MonoBehaviour
    {
        [Header("Shooting Settings")]
        [SerializeField] private GameObject enemyBulletPrefab;
        [SerializeField] private float minShootCooldown = 1f;
        [SerializeField] private float maxShootCooldown = 3f;
        [SerializeField] private float bulletSpawnOffset = 0.5f;

        private EnemyFormationManager _formationManager;
        private IGameManager _gameManager;
        private bool _isShootingActive = true;
        private bool _isInitialized = false;

        private void Start()
        {
            Initialize();
            StartCoroutine(ShootingRoutine());
        }

        private void Initialize()
        {
            _formationManager = GetComponent<EnemyFormationManager>();

            try
            {
                _gameManager = ServiceLocator.Instance.Get<IGameManager>();
                _gameManager.OnGameStateChanged += OnGameStateChanged;
                _isInitialized = true;
            }
            catch (System.Exception)
            {
                _isInitialized = false;
                Debug.LogWarning("GameManager not available for EnemyShootingManager, will try again...");
            }
        }

        private void OnGameStateChanged(GameState newState)
        {
            _isShootingActive = newState == GameState.Playing;
        }

        private IEnumerator ShootingRoutine()
        {
            while (true)
            {
                // Ждем инициализации если необходимо
                if (!_isInitialized || _gameManager == null || _formationManager == null)
                {
                    yield return new WaitForSeconds(0.1f);
                    if (!_isInitialized) Initialize();
                    continue;
                }

                if (_isShootingActive && _formationManager.HasEnemies())
                {
                    yield return new WaitForSeconds(Random.Range(minShootCooldown, maxShootCooldown));

                    if (_isShootingActive && _formationManager != null)
                    {
                        ShootWithRandomEnemy();
                    }
                }
                else
                {
                    yield return new WaitForSeconds(0.1f);
                }
            }
        }

        private void ShootWithRandomEnemy()
        {
            var randomEnemy = _formationManager.GetRandomEnemy();
            if (randomEnemy != null && enemyBulletPrefab != null)
            {
                var shootPosition = randomEnemy.transform.position + Vector3.down * bulletSpawnOffset;
                Instantiate(enemyBulletPrefab, shootPosition, Quaternion.identity);
            }
        }

        private void OnDestroy()
        {
            if (_gameManager != null)
                _gameManager.OnGameStateChanged -= OnGameStateChanged;
        }
    }
}