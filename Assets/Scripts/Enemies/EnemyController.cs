using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceInvaders.Enemies
{
    public class EnemyController : MonoBehaviour
    {
        [SerializeField] private int health = 1;
        [SerializeField] private int scoreValue = 10;

        public void TakeDamage(int damage)
        {
            health -= damage;
            if (health <= 0)
                Die();
        }

        private void Die()
        {
            // Уведомление о получении очков
            Destroy(gameObject);
        }
    }
}