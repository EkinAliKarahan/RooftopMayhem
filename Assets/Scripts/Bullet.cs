using UnityEngine;

// Mermi: düz gidiyor, rakibe çarpınca onu itiyor ve yok oluyor.
public class Bullet : MonoBehaviour
{
    public float speed = 18f;
    public float lifeTime = 2f;

    PlayerController owner;
    int direction;
    float knockback;

    // Mermi ateşlenince çalışıyor: kimin attığını, yönünü ve itme gücünü kaydedip mermiyi fırlatıyor
    public void Launch(PlayerController shooter, int shootDirection, float pushStrength)
    {
        owner = shooter;
        direction = shootDirection;
        knockback = pushStrength;
        GetComponent<Rigidbody2D>().linearVelocity = new Vector2(direction * speed, 0f);
        // Hiçbir şeye çarpmazsa 2 saniye sonra kendini yok ediyor
        Destroy(gameObject, lifeTime);
    }

    // Mermi bir şeye değince çalışıyor
    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        // Rakibe çarptıysa onu merminin gittiği yöne itiyor. Ateş eden oyuncu kendi mermisinden etkilenmiyor
        if (player != null && player != owner)
        {
            player.Push(new Vector2(direction * knockback, 0f));
            Destroy(gameObject);
        }
        // Zemine ya da platforma çarptıysa sadece yok oluyor
        else if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
