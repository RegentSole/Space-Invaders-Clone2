using UnityEngine;
using UnityEngine.Events;
using SpaceInvaders.Managers;

namespace SpaceInvaders.Enemies
{
    public class EnemyController : MonoBehaviour
    {
        [SerializeField] private int health = 1;
        [SerializeField] private int scoreValue = 10;
        [SerializeField] public UnityEvent onEnemyDeath;
        [SerializeField] public UnityEvent<int> onEnemyScored; // Новое событие для очков

        private EnemyFormationManager _formationManager;
        private IGameManager _gameManager;
        private ScoreManager _scoreManager;

        private void Start()
        {
            _formationManager = GetComponentInParent<EnemyFormationManager>();
            _gameManager = ServiceLocator.Instance.Get<IGameManager>();
            _scoreManager = ServiceLocator.Instance.Get<ScoreManager>();
        }

        public void TakeDamage(int damage)
        {
            health -= damage;
            if (health <= 0)
                Die();
        }

        private void Die()
        {
            onEnemyDeath?.Invoke();
            onEnemyScored?.Invoke(scoreValue);
            _scoreManager?.AddScore(scoreValue);
            _formationManager?.RemoveEnemy(this);
            Destroy(gameObject);
        }
    }
}