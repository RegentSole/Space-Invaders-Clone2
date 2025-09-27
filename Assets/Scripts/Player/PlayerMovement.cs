using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceInvaders.Player
{
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float speed = 5f;

        private float _leftBound;
        private float _rightBound;
        private Camera _mainCamera;
        private float _playerWidth;

        private void Start()
        {
            _mainCamera = Camera.main;
            CalculateBounds();
        }

        private void CalculateBounds()
        {
            var spriteRenderer = GetComponent<SpriteRenderer>();
            _playerWidth = spriteRenderer.bounds.size.x / 2;

            var screenBounds = _mainCamera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));
            _leftBound = -screenBounds.x + _playerWidth;
            _rightBound = screenBounds.x - _playerWidth;
        }

        public void Move(float horizontalInput)
        {
            if (horizontalInput == 0) return;

            var movement = new Vector3(horizontalInput * speed * Time.deltaTime, 0, 0);
            var newPosition = transform.position + movement;

            // Ограничение движения в пределах экрана
            newPosition.x = Mathf.Clamp(newPosition.x, _leftBound, _rightBound);
            transform.position = newPosition;
        }
    }
}
