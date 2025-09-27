// Managers/ScoreManager.cs
using UnityEngine;
using UnityEngine.Events;

namespace SpaceInvaders.Managers
{
    public class ScoreManager : MonoBehaviour
    {
        [SerializeField] private UnityEvent<int> onScoreChanged;

        private int _currentScore;

        public int CurrentScore => _currentScore;

        public void AddScore(int points)
        {
            _currentScore += points;
            onScoreChanged?.Invoke(_currentScore);
        }

        public void ResetScore()
        {
            _currentScore = 0;
            onScoreChanged?.Invoke(_currentScore);
        }
    }
}