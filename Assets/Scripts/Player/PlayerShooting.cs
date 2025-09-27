using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceInvaders.Player
{
    public class PlayerShooting : MonoBehaviour
    {
        [SerializeField] private GameObject bulletPrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float fireCooldown = 0.3f;

        private float _lastFireTime;

        public void Shoot()
        {
            if (Time.time - _lastFireTime < fireCooldown) return;

            Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
            _lastFireTime = Time.time;
        }
    }
}