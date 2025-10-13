// Bullets/BulletCollisionHandler.cs
using UnityEngine;
using SpaceInvaders.Player;
using SpaceInvaders.Enemies;

namespace SpaceInvaders.Bullets
{
    public class BulletCollisionHandler : MonoBehaviour
    {
        [SerializeField] private int damage = 1;
        [SerializeField] private bool isPlayerBullet = true;

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Для отладки
            Debug.Log($"Bullet hit: {other.name}, Tag: {other.tag}, isPlayerBullet: {isPlayerBullet}");

            if (isPlayerBullet)
            {
                // Пуля игрока попадает во врага
                var enemy = other.GetComponent<EnemyController>();
                if (enemy != null)
                {
                    Debug.Log("Player bullet hit enemy!");
                    enemy.TakeDamage(damage);
                    Destroy(gameObject);
                    return;
                }
            }
            else
            {
                // Пуля врага попадает в игрока
                var player = other.GetComponent<PlayerHealth>();
                if (player != null)
                {
                    Debug.Log("Enemy bullet hit player!");
                    player.TakeDamage(damage);
                    Destroy(gameObject);
                    return;
                }

                // Пуля врага также не должна попадать в других врагов
                var enemyHit = other.GetComponent<EnemyController>();
                if (enemyHit != null)
                {
                    // Игнорируем столкновение пули врага с другими врагами
                    return;
                }
            }

            // Уничтожаем пулю при столкновении с границами
            if (other.CompareTag("Boundary"))
            {
                Destroy(gameObject);
            }
        }
    }
}