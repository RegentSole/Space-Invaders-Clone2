using System;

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
            SetGameState(GameState.Playing);
            // Здесь будет логика ресета всех систем
        }

        public void SetGameState(GameState newState) // Сделаем публичным
        {
            if (CurrentState == newState) return;

            CurrentState = newState;
            OnGameStateChanged?.Invoke(newState);
        }
    }
}