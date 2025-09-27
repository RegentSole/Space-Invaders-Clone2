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
        [SerializeField] private UnityEvent onEnemyDeath;

        private EnemyFormationManager _formationManager;
        private IGameManager _gameManager;

        private void Start()
        {
            _formationManager = GetComponentInParent<EnemyFormationManager>();
            _gameManager = ServiceLocator.Instance.Get<IGameManager>();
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
            _formationManager?.RemoveEnemy(this);

            // TODO: Добавить систему очков
            Destroy(gameObject);
        }
    }
}