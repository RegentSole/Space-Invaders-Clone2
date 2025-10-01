// Enemies/EnemyController.cs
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

        private EnemyFormationManager _formationManager;
        private IGameManager _gameManager;
        private ScoreManager _scoreManager;
        private bool _isInitialized = false;

        private void Start()
        {
            Initialize();
        }

        private void Initialize()
        {
            _formationManager = GetComponentInParent<EnemyFormationManager>();

            try
            {
                _gameManager = ServiceLocator.Instance.Get<IGameManager>();
                _scoreManager = ServiceLocator.Instance.Get<ScoreManager>();
                _isInitialized = true;
            }
            catch (System.Exception)
            {
                _isInitialized = false;
                Invoke(nameof(Initialize), 0.1f);
            }
        }

        public void TakeDamage(int damage)
        {
            health -= damage;
            if (health <= 0)
                Die();
        }

        private void Die()
        {
            if (!_isInitialized) return;

            onEnemyDeath?.Invoke();
            _scoreManager?.AddScore(scoreValue);
            _formationManager?.RemoveEnemy(this);
            Destroy(gameObject);
        }
    }
}