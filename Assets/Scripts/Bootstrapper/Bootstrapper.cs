using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SpaceInvaders.Managers;

namespace SpaceInvaders
{
    public class GameBootstrapper : MonoBehaviour
    {
        [SerializeField] private GameSettings gameSettings;

        private void Awake()
        {
            // Инициализация основных систем
            ServiceLocator.Instance.Register(gameSettings);

            var gameManager = new GameManager();
            ServiceLocator.Instance.Register<IGameManager>(gameManager);

            gameManager.Initialize();
        }
    }
}