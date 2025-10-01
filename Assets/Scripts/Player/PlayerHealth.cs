// Player/PlayerHealth.cs
using UnityEngine;
using UnityEngine.Events;
using SpaceInvaders.Managers;

namespace SpaceInvaders.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private int maxHealth = 3;
        [SerializeField] public UnityEvent<int> onHealthChanged;
        [SerializeField] public UnityEvent onPlayerDeath;

        private int _currentHealth;
        private IGameManager _gameManager;
        private bool _isInitialized = false;

        public int CurrentHealth => _currentHealth;
        public int MaxHealth => maxHealth;

        private void Start()
        {
            Initialize();
        }

        private void Initialize()
        {
            _currentHealth = maxHealth;
            onHealthChanged?.Invoke(_currentHealth);

            // Пытаемся получить GameManager, но не падаем если он еще не доступен
            try
            {
                _gameManager = ServiceLocator.Instance.Get<IGameManager>();
                _isInitialized = true;
            }
            catch (System.Exception)
            {
                _isInitialized = false;
                // Попробуем снова в следующем кадре
                Invoke(nameof(Initialize), 0.1f);
            }
        }

        public void TakeDamage(int damage)
        {
            if (!_isInitialized || _currentHealth <= 0) return;

            _currentHealth -= damage;
            onHealthChanged?.Invoke(_currentHealth);

            if (_currentHealth <= 0)
            {
                onPlayerDeath?.Invoke();
                _gameManager?.SetGameState(GameState.GameOver);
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