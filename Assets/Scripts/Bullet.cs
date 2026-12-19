using UnityEngine;

// Flies straight, pushes the other player and destroys itself.
public class Bullet : MonoBehaviour
{
    public float speed = 18f;
    public float lifeTime = 2f;

    PlayerController owner;
    int direction;
    float knockback;

    public void Launch(PlayerController shooter, int shootDirection, float pushStrength)
    {
        owner = shooter;
        direction = shootDirection;
        knockback = pushStrength;
        GetComponent<Rigidbody2D>().linearVelocity = new Vector2(direction * speed, 0f);
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null && player != owner)
        {
            player.Push(new Vector2(direction * knockback, 0f));
            Destroy(gameObject);
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
