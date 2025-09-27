using System.Collections;
using System.Collections.Generic;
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

        private void Start()
        {
            _movement = GetComponent<PlayerMovement>();
            _shooting = GetComponent<PlayerShooting>();
            _gameManager = ServiceLocator.Instance.Get<IGameManager>();
        }

        private void Update()
        {
            if (_gameManager.CurrentState != GameState.Playing) return;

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