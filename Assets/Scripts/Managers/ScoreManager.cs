using UnityEngine.Events;

namespace SpaceInvaders.Managers
{
    public class ScoreManager
    {
        public UnityEvent<int> onScoreChanged { get; } = new UnityEvent<int>();

        private int _currentScore;

        public int CurrentScore => _currentScore;

        public void AddScore(int points)
        {
            _currentScore += points;
            onScoreChanged.Invoke(_currentScore);
        }

        public void ResetScore()
        {
            _currentScore = 0;
            onScoreChanged.Invoke(_currentScore);
        }
    }
}