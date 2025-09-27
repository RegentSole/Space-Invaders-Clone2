using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceInvaders.Bullets
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float speed = 7f;
        [SerializeField] private bool isPlayerBullet = true;
        [SerializeField] private int damage = 1;

        private void Update()
        {
            var direction = isPlayerBullet ? Vector3.up : Vector3.down;
            transform.Translate(direction * speed * Time.deltaTime);

            // Уничтожение пули при выходе за экран
            if (!IsOnScreen())
                Destroy(gameObject);
        }

        private bool IsOnScreen()
        {
            var viewportPosition = Camera.main.WorldToViewportPoint(transform.position);
            return viewportPosition.y > 0 && viewportPosition.y < 1;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Обработка столкновений будет добавлена позже
            Destroy(gameObject);
        }
    }
}
