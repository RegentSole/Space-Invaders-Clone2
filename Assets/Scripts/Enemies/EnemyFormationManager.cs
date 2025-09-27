using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceInvaders.Enemies
{
    public class EnemyFormationManager : MonoBehaviour
    {
        [SerializeField] private GameObject enemyPrefab;
        [SerializeField] private int rows = 5;
        [SerializeField] private int columns = 11;
        [SerializeField] private float spacing = 0.5f;
        [SerializeField] private float stepDownInterval = 1f;
        [SerializeField] private float stepDownDistance = 0.2f;

        private List<EnemyController> _enemies = new List<EnemyController>();
        private float _lastStepTime;
        private bool _movingRight = true;
        private float _moveSpeed = 0.1f;

        private void Start()
        {
            CreateFormation();
            _lastStepTime = Time.time;
        }

        private void Update()
        {
            if (Time.time - _lastStepTime >= stepDownInterval)
            {
                MoveFormation();
                _lastStepTime = Time.time;
            }
        }

        private void CreateFormation()
        {
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    var position = new Vector3(col * spacing, -row * spacing, 0);
                    var enemy = Instantiate(enemyPrefab, position, Quaternion.identity, transform);
                    _enemies.Add(enemy.GetComponent<EnemyController>());
                }
            }
        }

        private void MoveFormation()
        {
            // Простая логика движения как в Space Invaders
            transform.position += _movingRight ? Vector3.right * _moveSpeed : Vector3.left * _moveSpeed;

            // TODO: Проверка достижения границ и смена направления с шагом вниз
        }

        public void RemoveEnemy(EnemyController enemy)
        {
            _enemies.Remove(enemy);
            CheckVictoryCondition();
        }

        private void CheckVictoryCondition()
        {
            if (_enemies.Count == 0)
            {
                // Уведомление о победе
            }
        }
    }
}