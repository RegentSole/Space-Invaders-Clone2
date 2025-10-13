// Player/PlayerInputController.cs
using UnityEngine;
using SpaceInvaders.Managers;

namespace SpaceInvaders.Player
{
    public class PlayerInputController : MonoBehaviour
    {
        private PlayerMovement _movement;
        private PlayerShooting _shooting;
        private IGameManager _gameManager;
        private bool _isInitialized = false;

        private void Start()
        {
            _movement = GetComponent<PlayerMovement>();
            _shooting = GetComponent<PlayerShooting>();
            Initialize();
        }

        private void Initialize()
        {
            try
            {
                _gameManager = ServiceLocator.Instance.Get<IGameManager>();
                _isInitialized = true;
            }
            catch (System.Exception)
            {
                _isInitialized = false;
                Invoke(nameof(Initialize), 0.1f);
            }
        }

        private void Update()
        {
            if (!_isInitialized) return;

            HandleMovement();

            if (_gameManager.CurrentState != GameState.Playing) return;

            HandleShooting();
            HandleRestart();
        }

        private void HandleMovement()
        {
            // Используем GetKey для более плавного движения
            float horizontalInput = 0f;

            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
                horizontalInput = -1f;
            else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
                horizontalInput = 1f;

            _movement.Move(horizontalInput);
        }

        private void HandleShooting()
        {
            // Проверяем обе кнопки стрельбы
            if (Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0))
            {
                _shooting.Shoot();
            }
        }

        private void HandleRestart()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                _gameManager.RestartGame();
            }
        }
    }
}