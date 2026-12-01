using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int points = 10;
    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || other.isTrigger) return;
        if (other.GetComponentInParent<PlayerHealth>() == null) return;
        if (GameManage.Instance == null || GameManage.Instance.IsGameOver) return;

        collected = true;
        GameManage.Instance.AddScore(points);
        if (SoundManager.Instance != null) SoundManager.Instance.PlayCollectLife();
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
