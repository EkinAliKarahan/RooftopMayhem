using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Movement, jumping, shooting, bombs, lives and respawning for one player.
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
    public int airJumps = 1;                    // 1 = double jump
    public float airJumpSpeed = 9f;             // lower than the first jump, so players stay on screen

    [Header("Knockback")]
    public float knockbackTime = 0.3f;          // how long a hit weakens the player's control
    public float knockbackAcceleration = 12f;   // control strength during that time
    public float recoil = 0.8f;                 // share of the bullet's push that the shooter gets

    [Header("Lives and bombs")]
    public int maxLives = 3;
    public int bombsPerLife = 2;
    public float fallLimit = -7f;

    [Header("References")]
    public string playerName = "P1";
    public Transform spawnPoint;
    public Transform visual;            // flipped to face left or right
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

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        Lives = maxLives;
    }

    void Start()
    {
        Respawn();
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || Time.timeScale == 0f) return;

        moveInput = 0f;
        if (keyboard[leftKey].isPressed) moveInput -= 1f;
        if (keyboard[rightKey].isPressed) moveInput += 1f;
        if (moveInput != 0f) Face(moveInput > 0f ? 1 : -1);

        if (keyboard[jumpKey].wasPressedThisFrame) jumpPressed = true;
        if (keyboard[dropKey].wasPressedThisFrame) DropThroughPlatform();
        if (keyboard[fireKey].isPressed) Fire();
        if (keyboard[bombKey].wasPressedThisFrame) DropBomb();

        if (transform.position.y < fallLimit) LoseLife();
    }

    void FixedUpdate()
    {
        // Speed changes gradually instead of being set directly,
        // otherwise walking would cancel the push from bullets and bombs.
        float control = knockbackTimer > 0f ? knockbackAcceleration : acceleration;
        knockbackTimer -= Time.fixedDeltaTime;

        Vector2 velocity = rb.linearVelocity;
        velocity.x = Mathf.MoveTowards(velocity.x, moveInput * moveSpeed, control * Time.fixedDeltaTime);
        bool onGround = FindGround() != null;
        if (onGround) airJumpsLeft = airJumps;
        if (jumpPressed && (onGround || airJumpsLeft > 0))
        {
            if (!onGround) airJumpsLeft--;
            velocity.y = onGround ? jumpSpeed : airJumpSpeed;
            SoundManager.Play(jumpSound);
        }
        jumpPressed = false;
        rb.linearVelocity = velocity;
    }

    // The ground under the player's feet, or null while in the air.
    Collider2D FindGround()
    {
        if (rb.linearVelocity.y > 0.1f) return null;
        return Physics2D.OverlapBox(groundCheck.position, new Vector2(0.4f, 0.1f), 0f, groundLayer);
    }

    void DropThroughPlatform()
    {
        // Only one-way platforms have a PlatformEffector2D; the main roof stays solid.
        Collider2D ground = FindGround();
        if (ground != null && ground.GetComponent<PlatformEffector2D>() != null)
            StartCoroutine(IgnorePlatform(ground));
    }

    IEnumerator IgnorePlatform(Collider2D platform)
    {
        Physics2D.IgnoreCollision(bodyCollider, platform, true);
        yield return new WaitForSeconds(0.4f);
        Physics2D.IgnoreCollision(bodyCollider, platform, false);
    }

    void Fire()
    {
        if (Ammo <= 0 || Time.time < nextFireTime) return;

        nextFireTime = Time.time + fireInterval;
        Vector3 position = transform.position + new Vector3(facing * 0.3f, 0.1f, 0f);
        Bullet bullet = Instantiate(bulletPrefab, position, Quaternion.identity);
        bullet.Launch(this, facing, bulletKnockback);
        // A short kick for the shooter. Unlike a hit, it does not weaken the controls.
        if (knockbackTimer <= 0f)
            rb.linearVelocity += new Vector2(-facing * bulletKnockback * recoil, 0f);
        SoundManager.Play(shotSound);

        Ammo--;
        if (Ammo == 0) RemoveWeapon();
    }

    void DropBomb()
    {
        if (Bombs <= 0) return;
        Bombs--;
        Instantiate(bombPrefab, transform.position, Quaternion.identity);
        SoundManager.Play(bombDropSound);
    }

    public void GiveWeapon(WeaponPickup weapon)
    {
        Ammo = weapon.ammo;
        fireInterval = weapon.fireInterval;
        bulletKnockback = weapon.knockback;
        shotSound = weapon.shotSound;
        heldWeapon.sprite = weapon.GetComponent<SpriteRenderer>().sprite;
        heldWeapon.enabled = true;
    }

    void RemoveWeapon()
    {
        Ammo = 0;
        heldWeapon.enabled = false;
    }

    // Called by bullets and bombs.
    public void Push(Vector2 push)
    {
        rb.linearVelocity += push;
        knockbackTimer = knockbackTime;
    }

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

    void Face(int direction)
    {
        facing = direction;
        visual.localScale = new Vector3(direction, 1f, 1f);
    }
}
