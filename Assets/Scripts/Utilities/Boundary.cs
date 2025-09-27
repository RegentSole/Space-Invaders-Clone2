using UnityEngine;

namespace SpaceInvaders.Utilities
{
    public class Boundary : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            // Уничтожаем пули, которые вышли за границы
            if (other.CompareTag("Bullet"))
            {
                Destroy(other.gameObject);
            }
        }
    }
}