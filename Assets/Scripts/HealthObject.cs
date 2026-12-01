using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class HealthObject : MonoBehaviour
{
    [Tooltip("Positivo agrega vida; negativo quita vida.")]
    [SerializeField] private int healthChange = 1;
    [SerializeField] private bool consumeOnUse = true;

    // Evita aplicar el efecto dos veces si el jugador tiene varios colliders.
    private readonly Dictionary<Collider2D, PlayerHealth> contacts = new Dictionary<Collider2D, PlayerHealth>();
    private bool consumed;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (consumed || other.isTrigger || contacts.ContainsKey(other)) return;
        if (GameManage.Instance != null && GameManage.Instance.IsGameOver) return;

        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health == null) return;

        bool alreadyTouching = contacts.ContainsValue(health);
        contacts.Add(other, health);
        if (alreadyTouching) return;

        if (healthChange > 0)
        {
            health.AgregarVida(healthChange);
            if (SoundManager.Instance != null) SoundManager.Instance.PlayCollectLife();
            if (GameManage.Instance != null) GameManage.Instance.AddScore(1);
        }
        else if (healthChange < 0)
        {
            health.QuitarVida((int)System.Math.Min(-(long)healthChange, int.MaxValue));
            if (GameManage.Instance != null) GameManage.Instance.GameOver();
        }

        // Recoger un corazon suma score incluso con la vida completa.
        if (consumeOnUse && healthChange != 0)
        {
            consumed = true;
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        contacts.Remove(other);
    }

    private void OnDisable()
    {
        contacts.Clear();
    }

    private void Reset()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }
}
