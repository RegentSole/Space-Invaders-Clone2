using System;

namespace SpaceInvaders.Managers
{
    public interface IGameManager
    {
        GameState CurrentState { get; }
        event Action<GameState> OnGameStateChanged;
        void Initialize();
        void RestartGame();
        void SetGameState(GameState newState); // Добавим этот метод
    }

    public enum GameState
    {
        Playing,
        GameOver,
        Victory
    }
}