using UnityEngine;

// Waits, then throws every nearby player away, including the one who dropped it.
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

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        Invoke(nameof(Explode), fuseTime);
    }

    void Update()
    {
        // Blink faster as the explosion gets closer.
        timer += Time.deltaTime;
        bool red = Mathf.Sin(timer * timer * 12f) > 0f;
        spriteRenderer.color = red ? new Color(1f, 0.4f, 0.4f) : Color.white;
    }

    void Explode()
    {
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, radius, playerLayer))
        {
            Vector2 away = (hit.transform.position - transform.position).normalized;
            away.y = Mathf.Max(away.y, 0.6f);   // always lift the player a little
            hit.GetComponent<PlayerController>().Push(away.normalized * knockback);
        }

        Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        SoundManager.Play(explosionSound);
        Destroy(gameObject);
    }
}
