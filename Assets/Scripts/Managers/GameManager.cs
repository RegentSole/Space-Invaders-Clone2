using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SpaceInvaders.Managers
{
    public class GameManager : IGameManager
    {
        public GameState CurrentState { get; private set; }
        public event Action<GameState> OnGameStateChanged;

        public void Initialize()
        {
            SetGameState(GameState.Playing);
        }

        public void RestartGame()
        {
            // Перезагрузка текущей сцены
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void SetGameState(GameState newState)
        {
            if (CurrentState == newState) return;

            CurrentState = newState;
            OnGameStateChanged?.Invoke(newState);

            // Остановка/возобновление времени при смене состояния
            switch (newState)
            {
                case GameState.Playing:
                    Time.timeScale = 1f;
                    break;
                case GameState.GameOver:
                case GameState.Victory:
                    Time.timeScale = 0f; // Останавливаем игру
                    break;
            }
        }
    }
}