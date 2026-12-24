using UnityEngine;

namespace Lab03
{
    [RequireComponent(typeof(Collider))]
    public class DeathZone : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") && CloudGameManager.Instance != null)
            {
                CloudGameManager.Instance.TriggerGameOver();
            }
        }
    }
}