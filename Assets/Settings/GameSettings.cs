using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceInvaders
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "Space Invaders/Game Settings")]
    public class GameSettings : ScriptableObject
    {
        [Header("Player Settings")]
        public float playerSpeed = 5f;
        public int playerHealth = 3;
        public float fireCooldown = 0.3f;

        [Header("Enemy Settings")]
        public int enemyRows = 5;
        public int enemyColumns = 11;
        public float enemySpacing = 0.5f;
        public float enemyStepDownInterval = 1f;
        public float enemyStepDownDistance = 0.2f;
        public int hitsToDestroy = 1;
        public int scorePerEnemy = 10;

        [Header("Enemy Shooting")]
        public float minShootCooldown = 1f;
        public float maxShootCooldown = 3f;

        [Header("Bullet Settings")]
        public float playerBulletSpeed = 7f;
        public float enemyBulletSpeed = 5f;
    }
}
