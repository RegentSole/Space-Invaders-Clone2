// Bootstrapper/GameBootstrapper.cs
using UnityEngine;
using SpaceInvaders.Managers;

namespace SpaceInvaders
{
    [DefaultExecutionOrder(-100)] // Запускается перед всеми остальными скриптами
    public class GameBootstrapper : MonoBehaviour
    {
        [SerializeField] private GameSettings gameSettings;

        private void Awake()
        {
            // Убедимся, что у нас только один экземпляр Bootstrapper
            var existingBootstrappers = FindObjectsOfType<GameBootstrapper>();
            if (existingBootstrappers.Length > 1)
            {
                Destroy(gameObject);
                return;
            }

            InitializeServices();
        }

        private void InitializeServices()
        {
            // Сначала регистрируем настройки игры
            ServiceLocator.Instance.Register(gameSettings);

            // Затем создаем и регистрируем GameManager
            var gameManager = new GameManager();
            ServiceLocator.Instance.Register<IGameManager>(gameManager);

            // Создаем и регистрируем ScoreManager
            var scoreManager = new ScoreManager();
            ServiceLocator.Instance.Register(scoreManager);

            // Инициализируем GameManager
            gameManager.Initialize();

            Debug.Log("All services initialized successfully");
        }
    }
}