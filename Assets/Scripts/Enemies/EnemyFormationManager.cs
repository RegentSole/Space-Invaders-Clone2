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

        private void Start()
        {
            _mainCamera = Camera.main;
            _gameManager = ServiceLocator.Instance.Get<IGameManager>();
            CalculateBoundaries();
            CreateFormation();
            _lastStepTime = Time.time;
        }

        private void CalculateBoundaries()
        {
            var screenBounds = _mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));
            _leftBoundary = -screenBounds.x + boundaryOffset;
            _rightBoundary = screenBounds.x - boundaryOffset;
        }

        private void CreateFormation()
        {
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    var position = new Vector3(col * spacing, -row * spacing, 0);
                    var enemy = Instantiate(enemyPrefab, position, Quaternion.identity, transform);
                    var enemyController = enemy.GetComponent<EnemyController>();
                    _enemies.Add(enemyController);

                    // Подписываемся на смерть врага
                    enemyController.onEnemyDeath.AddListener(() => OnEnemyDeath(enemyController));
                }
            }
        }

        private void Update()
        {
            if (_gameManager.CurrentState != GameState.Playing) return;

            if (Time.time - _lastStepTime >= stepDownInterval)
            {
                MoveFormation();
                _lastStepTime = Time.time;
            }

            CheckGameOverCondition();
        }

        private void MoveFormation()
        {
            // Движение вправо/влево
            transform.position += _movingRight ? Vector3.right * horizontalSpeed : Vector3.left * horizontalSpeed;

            // Проверка границ и смена направления
            foreach (Transform enemy in transform)
            {
                if (_movingRight && enemy.position.x >= _rightBoundary)
                {
                    StepDown();
                    _movingRight = false;
                    break;
                }
                else if (!_movingRight && enemy.position.x <= _leftBoundary)
                {
                    StepDown();
                    _movingRight = true;
                    break;
                }
            }
        }

        private void StepDown()
        {
            transform.position += Vector3.down * stepDownDistance;
        }

        private void CheckGameOverCondition()
        {
            foreach (Transform enemy in transform)
            {
                if (enemy.position.y <= gameOverLineY)
                {
                    _gameManager.SetGameState(GameState.GameOver);
                    return;
                }
            }
        }

        private void OnEnemyDeath(EnemyController enemy)
        {
            _enemies.Remove(enemy);
            CheckVictoryCondition();
        }

        private void CheckVictoryCondition()
        {
            if (_enemies.Count == 0)
            {
                _gameManager.SetGameState(GameState.Victory);
            }
        }

        public void RemoveEnemy(EnemyController enemy)
        {
            _enemies.Remove(enemy);
        }
    }
}