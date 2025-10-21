// Player/PlayerShooting.cs
using UnityEngine;

namespace SpaceInvaders.Player
{
    public class PlayerShooting : MonoBehaviour
    {
        [SerializeField] private GameObject bulletPrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float fireCooldown = 0.3f;

        private float _lastFireTime;
        private GameSettings _gameSettings;

        private void Start()
        {
            _gameSettings = ServiceLocator.Instance.Get<GameSettings>();

            if (bulletPrefab == null)
            {
                Debug.LogError("BulletPrefab is not assigned in PlayerShooting!");
            }

            if (firePoint == null)
            {
                Debug.LogError("FirePoint is not assigned in PlayerShooting!");
            }
        }

        public void Shoot()
        {
            if (bulletPrefab == null || firePoint == null) return;

            if (Time.time - _lastFireTime < fireCooldown) return;

            Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
            _lastFireTime = Time.time;

            Debug.Log("Player shot!"); 
        }
    }
}