// Managers/SceneInitializer.cs
using UnityEngine;

namespace SpaceInvaders.Managers
{
    public class SceneInitializer : MonoBehaviour
    {
        private void Start()
        {
            // Гарантируем, что Bootstrapper существует
            if (FindObjectOfType<GameBootstrapper>() == null)
            {
                Debug.LogError("GameBootstrapper not found in scene! Please add it to the scene.");
            }
        }
    }
}