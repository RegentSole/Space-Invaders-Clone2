using UnityEngine;
using SpaceInvaders.Managers;

namespace SpaceInvaders
{
    public class GameBootstrapper : MonoBehaviour
    {
        [SerializeField] private GameSettings gameSettings;

        private void Awake()
        {
            // Проверяем, не инициализированы ли сервисы уже (при перезагрузке сцены)
            try
            {
                ServiceLocator.Instance.Get<GameSettings>();
                // Если исключения не произошло, сервисы уже инициализированы
                return;
            }
            catch
            {
                // Сервисы не инициализированы, продолжаем инициализацию
            }

            // Инициализация основных систем
            ServiceLocator.Instance.Register(gameSettings);

            var gameManager = new GameManager();
            ServiceLocator.Instance.Register<IGameManager>(gameManager);

            // ScoreManager должен быть MonoBehaviour, создадим его в сцене
            var scoreManagerObject = new GameObject("ScoreManager");
            var scoreManager = scoreManagerObject.AddComponent<ScoreManager>();
            ServiceLocator.Instance.Register(scoreManager);

            gameManager.Initialize();
        }
    }
}