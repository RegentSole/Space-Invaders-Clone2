using UnityEngine;
using UnityEngine.Events;
using SpaceInvaders.Managers;

namespace SpaceInvaders.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private int maxHealth = 3;
        [SerializeField] public UnityEvent<int> onHealthChanged; // Сделаем публичным
        [SerializeField] public UnityEvent onPlayerDeath; // Сделаем публичным

        private int _currentHealth;
        private IGameManager _gameManager;

        public int CurrentHealth => _currentHealth;
        public int MaxHealth => maxHealth;

        private void Start()
        {
            _gameManager = ServiceLocator.Instance.Get<IGameManager>();
            _currentHealth = maxHealth;
            onHealthChanged?.Invoke(_currentHealth);
        }

        public void TakeDamage(int damage)
        {
            if (_currentHealth <= 0) return;

            _currentHealth -= damage;
            onHealthChanged?.Invoke(_currentHealth);

            if (_currentHealth <= 0)
            {
                onPlayerDeath?.Invoke();
                _gameManager.SetGameState(GameState.GameOver);
            }
        }

        public void Heal(int healAmount)
        {
            _currentHealth = Mathf.Min(_currentHealth + healAmount, maxHealth);
            onHealthChanged?.Invoke(_currentHealth);
        }

        public void ResetHealth()
        {
            _currentHealth = maxHealth;
            onHealthChanged?.Invoke(_currentHealth);
        }
    }
}