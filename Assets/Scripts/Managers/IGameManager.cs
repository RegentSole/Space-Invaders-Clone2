using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace SpaceInvaders.Managers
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
}