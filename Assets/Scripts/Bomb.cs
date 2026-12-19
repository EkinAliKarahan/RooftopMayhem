using UnityEngine;

// Bomba: 2 saniye bekleyip patlıyor ve yakındaki herkesi, bırakan oyuncuyu da, savuruyor.
public class Bomb : MonoBehaviour
{
    public float fuseTime = 2f;
    public float radius = 3f;
    public float knockback = 15f;
    public LayerMask playerLayer;
    public GameObject explosionPrefab;
    public AudioClip explosionSound;

    SpriteRenderer spriteRenderer;
    float timer;

    // Bomba oluşunca geri sayımı başlatıyor
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        Invoke(nameof(Explode), fuseTime);
    }

    // Patlamaya yaklaştıkça bomba daha hızlı yanıp sönüyor
    void Update()
    {
        timer += Time.deltaTime;
        bool red = Mathf.Sin(timer * timer * 12f) > 0f;
        spriteRenderer.color = red ? new Color(1f, 0.4f, 0.4f) : Color.white;
    }

    // Patlama anı
    void Explode()
    {
        // Patlama alanının içindeki oyuncuları bulup bombadan uzağa doğru itiyor
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, radius, playerLayer))
        {
            Vector2 away = (hit.transform.position - transform.position).normalized;
            // Oyuncuyu her zaman biraz yukarı da kaldırıyor
            away.y = Mathf.Max(away.y, 0.6f);
            hit.GetComponent<PlayerController>().Push(away.normalized * knockback);
        }

        // Patlama efektini oluşturup sesi çalıyor, sonra bombayı yok ediyor
        Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        SoundManager.Play(explosionSound);
        Destroy(gameObject);
    }
}
