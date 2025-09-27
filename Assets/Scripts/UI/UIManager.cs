using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SpaceInvaders.Managers;
using SpaceInvaders.Player;

namespace SpaceInvaders.UI
{
    public class UIManager : MonoBehaviour
    {
        [Header("Health Display")]
        [SerializeField] private Transform healthContainer;
        [SerializeField] private GameObject healthIconPrefab;

        [Header("Score Display")]
        [SerializeField] private TextMeshProUGUI scoreText;

        [Header("Game Over/Victory Panels")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject victoryPanel;

        private PlayerHealth _playerHealth;
        private IGameManager _gameManager;
        private int _score;

        private void Start()
        {
            _gameManager = ServiceLocator.Instance.Get<IGameManager>();
            _playerHealth = FindObjectOfType<PlayerHealth>();

            if (_playerHealth != null)
            {
                _playerHealth.onHealthChanged.AddListener(UpdateHealthUI);
            }

            _gameManager.OnGameStateChanged += OnGameStateChanged;

            InitializeUI();
        }

        private void InitializeUI()
        {
            if (_playerHealth != null)
            {
                UpdateHealthUI(_playerHealth.MaxHealth);
            }
            UpdateScore(0);
            gameOverPanel.SetActive(false);
            victoryPanel.SetActive(false);
        }

        private void UpdateHealthUI(int currentHealth)
        {
            // Удаляем старые иконки здоровья
            foreach (Transform child in healthContainer)
                Destroy(child.gameObject);

            // Создаем новые иконки здоровья
            for (int i = 0; i < currentHealth; i++)
            {
                Instantiate(healthIconPrefab, healthContainer);
            }
        }

        public void UpdateScore(int newScore)
        {
            _score = newScore;
            scoreText.text = $"Score: {_score}";
        }

        private void OnGameStateChanged(GameState newState)
        {
            gameOverPanel.SetActive(newState == GameState.GameOver);
            victoryPanel.SetActive(newState == GameState.Victory);
        }

        private void OnDestroy()
        {
            if (_gameManager != null)
                _gameManager.OnGameStateChanged -= OnGameStateChanged;
        }
    }
}