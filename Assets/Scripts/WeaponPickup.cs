using UnityEngine;

// A weapon lying on the ground. Each weapon type is a prefab with its own values.
public class WeaponPickup : MonoBehaviour
{
    public int ammo = 12;
    public float fireInterval = 0.4f;
    public float knockback = 9f;
    public AudioClip shotSound;
    public AudioClip pickupSound;

    bool taken;

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null || taken) return;

        taken = true;
        player.GiveWeapon(this);
        SoundManager.Play(pickupSound);
        Destroy(gameObject);
    }
}
