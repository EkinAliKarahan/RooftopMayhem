using UnityEngine;

// Yerde duran silah. Tabanca ve makineli tüfek aynı scripti kullanıyor, sadece değerleri farklı.
public class WeaponPickup : MonoBehaviour
{
    public int ammo = 12;
    public float fireInterval = 0.4f;
    public float knockback = 9f;
    public AudioClip shotSound;
    public AudioClip pickupSound;

    bool taken;

    // Bir oyuncu silahın üstünden geçince çalışıyor
    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null || taken) return;

        // İki oyuncu aynı anda alamasın diye silahı alındı olarak işaretliyor,
        // sonra oyuncuya verip yerden siliyor
        taken = true;
        player.GiveWeapon(this);
        SoundManager.Play(pickupSound);
        Destroy(gameObject);
    }
}
