using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SpaceInvaders.Managers;
using SpaceInvaders.Player;
using SpaceInvaders.Enemies;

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
        [SerializeField] private TextMeshProUGUI finalScoreText;
        [SerializeField] private Button restartButton;

        private PlayerHealth _playerHealth;
        private IGameManager _gameManager;
        private ScoreManager _scoreManager;
        private int _score;

        private void Start()
        {
            _gameManager = ServiceLocator.Instance.Get<IGameManager>();
            _scoreManager = ServiceLocator.Instance.Get<ScoreManager>();
            _playerHealth = FindObjectOfType<PlayerHealth>();

            InitializeEventListeners();
            InitializeUI();
            SetupRestartButton();
        }

        private void InitializeEventListeners()
        {
            if (_playerHealth != null)
            {
                _playerHealth.onHealthChanged.AddListener(UpdateHealthUI);
            }

            if (_scoreManager != null)
            {
                _scoreManager.onScoreChanged.AddListener(UpdateScore);
            }

            _gameManager.OnGameStateChanged += OnGameStateChanged;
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

        private void SetupRestartButton()
        {
            restartButton.onClick.AddListener(() => _gameManager.RestartGame());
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

        private void UpdateScore(int newScore)
        {
            _score = newScore;
            scoreText.text = $"Score: {_score}";
        }

        private void OnGameStateChanged(GameState newState)
        {
            gameOverPanel.SetActive(newState == GameState.GameOver);
            victoryPanel.SetActive(newState == GameState.Victory);

            if (newState == GameState.GameOver || newState == GameState.Victory)
            {
                finalScoreText.text = $"Final Score: {_score}";
            }
        }

        private void OnDestroy()
        {
            if (_gameManager != null)
                _gameManager.OnGameStateChanged -= OnGameStateChanged;
        }
    }
}