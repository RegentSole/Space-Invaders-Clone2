// Bullets/Bullet.cs
using UnityEngine;

namespace SpaceInvaders.Bullets
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float speed = 7f;
        [SerializeField] private bool isPlayerBullet = true;
        [SerializeField] private int damage = 1;

        private void Start()
        {
            // Автоматически уничтожаем пулю через 3 секунды на всякий случай
            Destroy(gameObject, 3f);
        }

        private void Update()
        {
            // Движение пули
            var direction = isPlayerBullet ? Vector3.up : Vector3.down;
            transform.Translate(direction * speed * Time.deltaTime);

            // Уничтожение при выходе за экран
            if (!IsOnScreen())
                Destroy(gameObject);
        }

        private bool IsOnScreen()
        {
            if (Camera.main == null) return true;

            var viewportPosition = Camera.main.WorldToViewportPoint(transform.position);
            return viewportPosition.x > 0 && viewportPosition.x < 1 &&
                   viewportPosition.y > 0 && viewportPosition.y < 1;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (isPlayerBullet)
            {
                // Пуля игрока попадает во врага
                var enemy = other.GetComponent<Enemies.EnemyController>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                    Destroy(gameObject);
                }
            }
            else
            {
                // Пуля врага попадает в игрока
                var player = other.GetComponent<Player.PlayerHealth>();
                if (player != null)
                {
                    player.TakeDamage(damage);
                    Destroy(gameObject);
                }
            }
        }
    }
}