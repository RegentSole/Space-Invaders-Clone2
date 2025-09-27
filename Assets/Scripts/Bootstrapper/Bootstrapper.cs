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
            if (ServiceLocator.Instance.Get<GameSettings>() == null)
            {
                // Инициализация основных систем
                ServiceLocator.Instance.Register(gameSettings);

                var gameManager = new GameManager();
                ServiceLocator.Instance.Register<IGameManager>(gameManager);

                var scoreManager = new ScoreManager();
                ServiceLocator.Instance.Register(scoreManager);

                gameManager.Initialize();
            }
        }
    }
}