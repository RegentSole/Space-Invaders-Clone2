// Enemies/EnemyFormationManager.cs
using System.Collections.Generic;
using UnityEngine;
using SpaceInvaders.Managers;

namespace SpaceInvaders.Enemies
{
    public class EnemyFormationManager : MonoBehaviour
    {
        [Header("Formation Settings")]
        [SerializeField] private GameObject enemyPrefab;
        [SerializeField] private int rows = 5;
        [SerializeField] private int columns = 11;
        [SerializeField] private float spacing = 0.5f;
        [SerializeField] private float startYPosition = 2f;

        [Header("Movement Settings")]
        [SerializeField] private float stepDownInterval = 1f;
        [SerializeField] private float stepDownDistance = 0.2f;
        [SerializeField] private float horizontalSpeed = 0.1f;
        [SerializeField] private float boundaryOffset = 0.5f;

        [Header("Game Over Settings")]
        [SerializeField] private float gameOverLineY = -3f;

        private List<EnemyController> _enemies = new List<EnemyController>();
        private float _lastStepTime;
        private bool _movingRight = true;
        private float _leftBoundary;
        private float _rightBoundary;
        private Camera _mainCamera;
        private IGameManager _gameManager;
        private bool _isInitialized = false;

        private void Start()
        {
            Initialize();
        }

        private void Initialize()
        {
            _mainCamera = Camera.main;
            CalculateBoundaries();
            CreateFormation();
            _lastStepTime = Time.time;

            // Пытаемся получить GameManager, но не падаем если он еще не доступен
            try
            {
                _gameManager = ServiceLocator.Instance.Get<IGameManager>();
                _isInitialized = true;
            }
            catch (System.Exception)
            {
                _isInitialized = false;
                Debug.LogWarning("GameManager not available yet, will try again...");
            }
        }

        private void Update()
        {
            // Если не инициализирован, пытаемся инициализироваться
            if (!_isInitialized)
            {
                Initialize();
                return;
            }

            if (_gameManager == null || _gameManager.CurrentState != GameState.Playing)
                return;

            if (Time.time - _lastStepTime >= stepDownInterval)
            {
                MoveFormation();
                _lastStepTime = Time.time;
            }

            CheckGameOverCondition();
        }

        private void CalculateBoundaries()
        {
            if (_mainCamera == null)
            {
                _mainCamera = Camera.main;
                if (_mainCamera == null) return;
            }

            var screenBounds = _mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));
            _leftBoundary = -screenBounds.x + boundaryOffset;
            _rightBoundary = screenBounds.x - boundaryOffset;
        }

        // Enemies/EnemyFormationManager.cs (обновленный метод CreateFormation)
        private void CreateFormation()
        {
            // Очищаем список врагов перед созданием новой формации
            _enemies.Clear();

            // Удаляем старых врагов если есть
            foreach (Transform child in transform)
            {
                Destroy(child.gameObject);
            }

            // Рассчитываем начальную позицию для центрирования формации
            float formationWidth = (columns - 1) * spacing;
            float formationHeight = (rows - 1) * spacing;

            float startX = -formationWidth / 2f; // Центрируем по X
            float startY = startYPosition; // Начальная позиция по Y

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    // Позиция для текущего врага
                    float x = startX + col * spacing;
                    float y = startY - row * spacing; // Каждый следующий ряд ниже

                    Vector3 position = new Vector3(x, y, 0);

                    var enemy = Instantiate(enemyPrefab, position, Quaternion.identity, transform);
                    var enemyController = enemy.GetComponent<EnemyController>();

                    if (enemyController != null)
                    {
                        _enemies.Add(enemyController);
                        enemyController.onEnemyDeath.AddListener(() => OnEnemyDeath(enemyController));
                    }
                }
            }

            Debug.Log($"Enemy formation created: {rows} rows, {columns} columns, at Y={startYPosition}");
        }



        private void MoveFormation()
        {
            if (transform == null) return;

            // Движение вправо/влево
            transform.position += _movingRight ? Vector3.right * horizontalSpeed : Vector3.left * horizontalSpeed;

            // Проверка границ и смена направления
            bool shouldStepDown = false;
            foreach (Transform enemy in transform)
            {
                if (enemy == null) continue;

                if (_movingRight && enemy.position.x >= _rightBoundary)
                {
                    shouldStepDown = true;
                    _movingRight = false;
                    break;
                }
                else if (!_movingRight && enemy.position.x <= _leftBoundary)
                {
                    shouldStepDown = true;
                    _movingRight = true;
                    break;
                }
            }

            if (shouldStepDown)
            {
                StepDown();
            }
        }

        private void StepDown()
        {
            transform.position += Vector3.down * stepDownDistance;
        }

        private void CheckGameOverCondition()
        {
            if (_gameManager == null) return;

            foreach (Transform enemy in transform)
            {
                if (enemy != null && enemy.position.y <= gameOverLineY)
                {
                    _gameManager.SetGameState(GameState.GameOver);
                    return;
                }
            }
        }

        private void OnEnemyDeath(EnemyController enemy)
        {
            if (enemy != null && _enemies.Contains(enemy))
            {
                _enemies.Remove(enemy);
                CheckVictoryCondition();
            }
        }

        private void CheckVictoryCondition()
        {
            if (_gameManager == null) return;

            if (_enemies.Count == 0)
            {
                _gameManager.SetGameState(GameState.Victory);
            }
        }

        public void RemoveEnemy(EnemyController enemy)
        {
            if (enemy != null)
                _enemies.Remove(enemy);
        }

        public bool HasEnemies()
        {
            return _enemies.Count > 0;
        }

        public EnemyController GetRandomEnemy()
        {
            if (_enemies.Count == 0) return null;

            var randomIndex = Random.Range(0, _enemies.Count);
            return _enemies[randomIndex];
        }

        public List<EnemyController> GetEnemies()
        {
            return new List<EnemyController>(_enemies);
        }
    }
}