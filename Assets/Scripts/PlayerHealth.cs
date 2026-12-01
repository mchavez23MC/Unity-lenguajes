using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 5;
    [SerializeField, Min(0)] private int currentHealth = 5;

    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;

    private void Awake()
    {
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
    }

    public void AgregarVida(int cantidad)
    {
        if (cantidad <= 0) return;
        currentHealth += Mathf.Min(cantidad, maxHealth - currentHealth);
        Debug.Log($"Vida: {currentHealth}/{maxHealth}", this);
    }

    public void QuitarVida(int cantidad)
    {
        if (cantidad <= 0) return;
        int previousHealth = currentHealth;
        currentHealth -= Mathf.Min(cantidad, currentHealth);
        Debug.Log($"Vida: {currentHealth}/{maxHealth}", this);
        if (previousHealth > 0 && currentHealth == 0 && GameManage.Instance != null)
        {
            GameManage.Instance.GameOver();
        }
    }

    private void OnValidate()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
    }
}
