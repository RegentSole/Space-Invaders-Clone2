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

        private void Start()
        {
            _formationManager = GetComponent<EnemyFormationManager>();
            _gameManager = ServiceLocator.Instance.Get<IGameManager>();
            _gameManager.OnGameStateChanged += OnGameStateChanged;

            StartCoroutine(ShootingRoutine());
        }

        private void OnGameStateChanged(GameState newState)
        {
            _isShootingActive = newState == GameState.Playing;
        }

        private IEnumerator ShootingRoutine()
        {
            while (true)
            {
                if (_isShootingActive && _formationManager.HasEnemies())
                {
                    yield return new WaitForSeconds(Random.Range(minShootCooldown, maxShootCooldown));

                    if (_isShootingActive)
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
            if (randomEnemy != null)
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