using UnityEngine;

[RequireComponent(typeof(PlayerHealth))]
public class PlayerCollision : MonoBehaviour
{
    private PlayerHealth health;

    private void Awake()
    {
        health = GetComponent<PlayerHealth>();
    }

    private void OnCollisionEnter2D(Collision2D collisionInfo)
    {
        // Para obstaculos solidos. Los prefabs con trigger usan HealthObject.
        if (collisionInfo.collider.CompareTag("Obstacle"))
        {
            health.QuitarVida(1);
            if (GameManage.Instance != null) GameManage.Instance.GameOver();
        }
    }
}
