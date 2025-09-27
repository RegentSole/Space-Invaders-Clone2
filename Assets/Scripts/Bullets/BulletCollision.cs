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
            if (isPlayerBullet)
            {
                var enemy = other.GetComponent<EnemyController>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                    Destroy(gameObject);
                }
            }
            else
            {
                var player = other.GetComponent<PlayerHealth>();
                if (player != null)
                {
                    player.TakeDamage(damage);
                    Destroy(gameObject);
                }
            }

            // Уничтожаем пулю при столкновении с границами или другими объектами
            if (other.CompareTag("Boundary"))
            {
                Destroy(gameObject);
            }
        }
    }
}