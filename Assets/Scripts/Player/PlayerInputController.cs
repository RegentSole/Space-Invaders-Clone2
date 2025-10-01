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
            if (!_isInitialized || _gameManager.CurrentState != GameState.Playing) return;

            HandleMovement();
            HandleShooting();
            HandleRestart();
        }

        private void HandleMovement()
        {
            float horizontalInput = Input.GetAxis("Horizontal");
            _movement.Move(horizontalInput);
        }

        private void HandleShooting()
        {
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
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