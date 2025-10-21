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
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void SetGameState(GameState newState)
        {
            if (CurrentState == newState) return;

            CurrentState = newState;
            OnGameStateChanged?.Invoke(newState);

            switch (newState)
            {
                case GameState.Playing:
                    Time.timeScale = 1f;
                    break;
                case GameState.GameOver:
                case GameState.Victory:
                    Time.timeScale = 0f; 
                    break;
            }
        }
    }
}