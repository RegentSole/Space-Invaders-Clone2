using System.Collections;
using System.Collections.Generic;
using System;

namespace SpaceInvaders
{
    public interface IGameManager
    {
        GameState CurrentState { get; }
        event Action<GameState> OnGameStateChanged;
        void Initialize();
        void RestartGame();
    }

    public enum GameState
    {
        Playing,
        GameOver,
        Victory
    }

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
            SetGameState(GameState.Playing);
            // Здесь будет логика ресета всех систем
        }

        private void SetGameState(GameState newState)
        {
            if (CurrentState == newState) return;

            CurrentState = newState;
            OnGameStateChanged?.Invoke(newState);
        }
    }
}
