using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Bir oyuncunun her şeyi burada: hareket, zıplama, ateş etme, bomba, can ve yeniden doğma.
// İki oyuncu da aynı scripti kullanıyor, sadece tuşları farklı.
public class PlayerController : MonoBehaviour
{
    [Header("Controls")]
    public Key leftKey = Key.A;
    public Key rightKey = Key.D;
    public Key jumpKey = Key.W;
    public Key dropKey = Key.S;
    public Key fireKey = Key.F;
    public Key bombKey = Key.B;

    [Header("Movement")]
    public float moveSpeed = 7f;
    public float acceleration = 70f;
    public float jumpSpeed = 14f;
    public int airJumps = 1;   // havadaki zıplama hakkı, 1 = çift zıplama
    public float airJumpSpeed = 9f;   // ikinci zıplamanın gücü

    [Header("Knockback")]
    public float knockbackTime = 0.3f;   // vurulunca kontrolün zayıf kaldığı süre
    public float knockbackAcceleration = 12f;   // bu süredeki kontrol gücü
    public float recoil = 0.8f;   // merminin itme gücünün ne kadarı ateş edene geri dönüyor

    [Header("Lives and bombs")]
    public int maxLives = 3;
    public int bombsPerLife = 2;
    public float fallLimit = -7f;

    [Header("References")]
    public string playerName = "P1";
    public Transform spawnPoint;
    public Transform visual;   // karakterin görseli, sağa sola dönen kısım
    public Transform groundCheck;
    public LayerMask groundLayer;
    public SpriteRenderer heldWeapon;
    public Bullet bulletPrefab;
    public Bomb bombPrefab;

    [Header("Sounds")]
    public AudioClip jumpSound;
    public AudioClip bombDropSound;
    public AudioClip fallSound;

    public int Lives { get; private set; }
    public int Bombs { get; private set; }
    public int Ammo { get; private set; }

    Rigidbody2D rb;
    Collider2D bodyCollider;
    float moveInput;
    bool jumpPressed;
    int airJumpsLeft;
    int facing = 1;
    float knockbackTimer;
    float nextFireTime;
    float fireInterval;
    float bulletKnockback;
    AudioClip shotSound;

    // Oyun başlarken oyuncunun parçalarını bulup canını dolduruyor
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        Lives = maxLives;
    }

    // Oyuncuyu başlangıç noktasına koyuyor
    void Start()
    {
        Respawn();
    }

    // Bu kısım her karede çalışıyor: tuşlara bakıyor ve oyuncu düştü mü diye kontrol ediyor
    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        // Oyun duraklatıldıysa tuşları dikkate almıyor
        if (keyboard == null || Time.timeScale == 0f) return;

        // Sağa mı sola mı gidileceğini belirliyor ve karakteri o yöne çeviriyor
        moveInput = 0f;
        if (keyboard[leftKey].isPressed) moveInput -= 1f;
        if (keyboard[rightKey].isPressed) moveInput += 1f;
        if (moveInput != 0f) Face(moveInput > 0f ? 1 : -1);

        // Zıplama, aşağı inme, ateş ve bomba tuşları.
        // Ateş tuşu basılı tutulabiliyor, diğerleri her basışta bir kez çalışıyor
        if (keyboard[jumpKey].wasPressedThisFrame) jumpPressed = true;
        if (keyboard[dropKey].wasPressedThisFrame) DropThroughPlatform();
        if (keyboard[fireKey].isPressed) Fire();
        if (keyboard[bombKey].wasPressedThisFrame) DropBomb();

        // Oyuncu ekranın altına düştüyse can kaybediyor
        if (transform.position.y < fallLimit) LoseLife();
    }

    // Fizikle ilgili kısım: yürüme ve zıplama burada uygulanıyor
    void FixedUpdate()
    {
        // Oyuncu yeni vurulduysa kısa bir süre kontrolü zayıflıyor, yoksa yürüyerek itmeyi hemen iptal edebilirdi
        float control = knockbackTimer > 0f ? knockbackAcceleration : acceleration;
        knockbackTimer -= Time.fixedDeltaTime;

        Vector2 velocity = rb.linearVelocity;
        // Hızı bir anda değil, yavaş yavaş istenen hıza yaklaştırıyor
        velocity.x = Mathf.MoveTowards(velocity.x, moveInput * moveSpeed, control * Time.fixedDeltaTime);
        // Yere basınca havadaki zıplama hakkı yenileniyor
        bool onGround = FindGround() != null;
        if (onGround) airJumpsLeft = airJumps;
        // Çift zıplama: yerdeyken normal zıplıyor, havadayken bir hakkı daha var.
        // İkinci zıplama biraz daha alçak, yoksa oyuncu ekrandan çok fazla çıkıyordu
        if (jumpPressed && (onGround || airJumpsLeft > 0))
        {
            if (!onGround) airJumpsLeft--;
            velocity.y = onGround ? jumpSpeed : airJumpSpeed;
            SoundManager.Play(jumpSound);
        }
        jumpPressed = false;
        rb.linearVelocity = velocity;
    }

    // Oyuncunun ayağının altında zemin var mı diye bakıyor, havadaysa null döndürüyor
    Collider2D FindGround()
    {
        if (rb.linearVelocity.y > 0.1f) return null;
        return Physics2D.OverlapBox(groundCheck.position, new Vector2(0.4f, 0.1f), 0f, groundLayer);
    }

    // Aşağı tuşuna basınca platformun içinden aşağı iniyor.
    // Sadece ince platformlarda çalışıyor, ana çatıdan geçilemiyor
    void DropThroughPlatform()
    {
        Collider2D ground = FindGround();
        if (ground != null && ground.GetComponent<PlatformEffector2D>() != null)
            StartCoroutine(IgnorePlatform(ground));
    }

    // Platformla çarpışmayı 0.4 saniye kapatıp tekrar açıyor
    IEnumerator IgnorePlatform(Collider2D platform)
    {
        Physics2D.IgnoreCollision(bodyCollider, platform, true);
        yield return new WaitForSeconds(0.4f);
        Physics2D.IgnoreCollision(bodyCollider, platform, false);
    }

    // Ateş etme: mermiyi oluşturuyor, sesi çalıyor ve cephaneyi azaltıyor
    void Fire()
    {
        // Mermi bittiyse ya da silah henüz hazır değilse ateş etmiyor
        if (Ammo <= 0 || Time.time < nextFireTime) return;

        nextFireTime = Time.time + fireInterval;
        // Mermiyi oyuncunun baktığı tarafta oluşturup fırlatıyor
        Vector3 position = transform.position + new Vector3(facing * 0.3f, 0.1f, 0f);
        Bullet bullet = Instantiate(bulletPrefab, position, Quaternion.identity);
        bullet.Launch(this, facing, bulletKnockback);
        // Bu kısım silah ateşlenince silahı sıkan kullanıcıya geri tepme uyguluyor
        if (knockbackTimer <= 0f)
            rb.linearVelocity += new Vector2(-facing * bulletKnockback * recoil, 0f);
        SoundManager.Play(shotSound);

        // Son mermi de bittiyse silah elinden gidiyor
        Ammo--;
        if (Ammo == 0) RemoveWeapon();
    }

    // Oyuncunun bombası varsa bulunduğu yere bir bomba bırakıyor
    void DropBomb()
    {
        if (Bombs <= 0) return;
        Bombs--;
        Instantiate(bombPrefab, transform.position, Quaternion.identity);
        SoundManager.Play(bombDropSound);
    }

    // Yerden silah alınınca çalışıyor: silahın mermisini, hızını, itme gücünü ve sesini oyuncuya veriyor
    public void GiveWeapon(WeaponPickup weapon)
    {
        Ammo = weapon.ammo;
        fireInterval = weapon.fireInterval;
        bulletKnockback = weapon.knockback;
        shotSound = weapon.shotSound;
        heldWeapon.sprite = weapon.GetComponent<SpriteRenderer>().sprite;
        heldWeapon.enabled = true;
    }

    // Oyuncunun elindeki silahı kaldırıyor
    void RemoveWeapon()
    {
        Ammo = 0;
        heldWeapon.enabled = false;
    }

    // Mermi ya da bomba isabet edince oyuncuyu iten kısım
    public void Push(Vector2 push)
    {
        rb.linearVelocity += push;
        knockbackTimer = knockbackTime;
    }

    // Düşen oyuncunun canını bir azaltıyor. Canı kaldıysa yeniden doğuyor, kalmadıysa tur bitiyor
    void LoseLife()
    {
        Lives--;
        SoundManager.Play(fallSound);
        if (Lives > 0)
        {
            Respawn();
        }
        else
        {
            gameObject.SetActive(false);
            GameManager.Instance.PlayerLost(this);
        }
    }

    // Oyuncuyu silahsız ve bombaları dolu şekilde başlangıç noktasına geri getiriyor
    void Respawn()
    {
        RemoveWeapon();
        Bombs = bombsPerLife;
        knockbackTimer = 0f;
        rb.linearVelocity = Vector2.zero;
        rb.position = spawnPoint.position;
        transform.position = spawnPoint.position;
        Face(spawnPoint.position.x < 0f ? 1 : -1);
    }

    // Karakteri sağa ya da sola çeviriyor
    void Face(int direction)
    {
        facing = direction;
        visual.localScale = new Vector3(direction, 1f, 1f);
    }
}
