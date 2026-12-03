using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]

public class PlayerColorInteraction : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private SpriteRenderer playerSprite;

    private ColorPalette targetPalette;

    private void Awake()
    {
        if (playerSprite == null)
        {
            playerSprite = GetComponent<SpriteRenderer>();
        }
    }

    private void Update()
    {
        //color selection
        if (targetPalette == null)
            return;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.zKey.wasPressedThisFrame)
        {
            ApplyColor(0);
        }

        else if (Keyboard.current.xKey.wasPressedThisFrame)
        {
            ApplyColor(1);
        }

        else if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            ApplyColor(2);
        }
    }
    //player color = selected color
    private void ApplyColor(int index)
    {
        if (targetPalette.TryGetColor(index, out Color selectedColor))
        {
            playerSprite.color = selectedColor;

            Debug.Log("color nr" + (index + 1));
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        ColorPalette palette =
            other.GetComponentInParent<ColorPalette>();

        if (palette != null)
        {
            targetPalette = palette;

            Debug.Log("in range");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        ColorPalette palette =
            other.GetComponentInParent<ColorPalette>();

        if (palette == targetPalette)
        {
            targetPalette = null;

            Debug.Log("out of range");
        }
    }
}

public class PlayerScript : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Movement")]
    [SerializeField] private float verticalSpeed;
    [SerializeField] private float[] layerPositionValues;

    [Header("Projectiles")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private GameObject fireballPrefab;

    [Header("Invincibility")]
    [SerializeField] private float invincibilityDuration;

    [Header("Grace")]
    [SerializeField] private float gracePeriod;
    [SerializeField] Sprite graceSprite;
    [SerializeField] Sprite normalSprite;
    [SerializeField] private float graceTimer;

    [Header("Powerups")]
    [SerializeField] private float timeSlowDuration;
    [SerializeField] private float timeSlowMinScale;
    [SerializeField] private GameObject shield;
    [SerializeField] private GameObject sword;
    [SerializeField] private float shieldLifetime;
    [SerializeField] private float swordLifetime;
    private IEnumerator shieldTimer;
    private IEnumerator swordTimer;

    //Runtime state
    private bool dead;
    private bool invincible;
    private bool timeSlowActivated;
    private float timeSlowTimer;
    private bool shieldActive;
    private bool swordActive;


    private enum layerPositions
    {
        Left = 0,
        Middle = 1,
        Right = 2,
        OutOfBoundsLeft = 3,
        OutOfBoundsRight = 4
    }

    private layerPositions layerPosition;

    void Start()
    {
        layerPosition = layerPositions.Middle;

        SpellManager.invincibilityEvent += StartInvincibility;
        SpellManager.fireballEvent += SpawnFireball;
        SpellManager.timeslowEvent += ActivateTimeSlow;
        SpellManager.shieldEvent += ActivateShield;
        SpellManager.swordEvent += ActivateSword;
        GameManager.Instance.SetPlayer(this);

        dead = false;

        shieldTimer = ShieldTimer();
        swordTimer = SwordTimer();
    }

    void Update()
    {
        if (!dead)
        {
            Movement();
            Shooting();
            CalculateTimeSlow();
            CalculateGraceTimer();
        }
    }

    public void ActivateTimeSlow()
    {
        timeSlowActivated = true;
        timeSlowTimer = timeSlowDuration;
    }

    private void CalculateGraceTimer()
    {
        if (graceTimer > 0)
        {
            graceTimer -= Time.deltaTime;
            gameObject.GetComponent<SpriteRenderer>().sprite = graceSprite;
        }
        else
        {
            gameObject.GetComponent<SpriteRenderer>().sprite = normalSprite;
        }
    }

    private void CalculateTimeSlow()
    {
        if (timeSlowActivated)
        {
            timeSlowTimer -= Time.deltaTime;
            if (timeSlowTimer <= 0)
            {
                timeSlowActivated = false;
                GameManager.Instance.SetTimeSlowScale(1f); // Reset skali w Managerze
            }
            else
            {
                float progress = (timeSlowDuration - timeSlowTimer) / timeSlowDuration;
                float currentScale = Mathf.Max(progress, timeSlowMinScale);
                GameManager.Instance.SetTimeSlowScale(currentScale); // Aktualizacja skali
            }
        }
    }

    public void ActivateShield()
    {
        StopCoroutine(shieldTimer);
        DeactivateSword();
        shield.SetActive(true);
        shieldActive = true;
        StartCoroutine(shieldTimer);
    }

    private IEnumerator ShieldTimer()
    {
        yield return new WaitForSeconds(shieldLifetime);
        DeactivateShield();
    }

    public void ActivateSword()
    {
        StopCoroutine(swordTimer);
        DeactivateShield();
        sword.SetActive(true);
        swordActive = true;
        StartCoroutine(swordTimer);
    }

    private IEnumerator SwordTimer()
    {
        yield return new WaitForSeconds(swordLifetime);
        DeactivateSword();
    }

    private void DeactivateShield()
    {
        shield.SetActive(false);
        shieldActive = false;
    }

    private void DeactivateSword()
    {
        sword.SetActive(false);
        swordActive = false;
    }

    private void Movement()
    {
        //Move up
        if (PlayerInputManager.Instance.leftClicked)
        {
            if ((int)layerPosition > 0)
            {
                layerPosition -= 1;
            }
            else
            {
                layerPosition = layerPositions.OutOfBoundsLeft;
            }
        }
        //Move down
        if (PlayerInputManager.Instance.rightClicked)
        {
            if ((int)layerPosition < 3)
            {
                layerPosition += 1;
            }
            else
            {
                layerPosition = layerPositions.OutOfBoundsRight;
            }
        }
        //Align to layer position
        Vector3 currentPos = transform.position;
        float targetYPos = layerPositionValues[(int)layerPosition];
        float lerpedYPos = Mathf.Lerp(currentPos.y, targetYPos, verticalSpeed * Time.deltaTime);
        transform.position = new Vector3(currentPos.x, lerpedYPos, currentPos.z);

        if (layerPosition == layerPositions.OutOfBoundsRight)
        {
            if (currentPos.y - 0.5f < layerPositionValues[(int)layerPositions.OutOfBoundsRight])
            {
                layerPosition = layerPositions.Left;
                transform.position = new Vector3(
                    currentPos.x,
                    layerPositionValues[(int)layerPositions.OutOfBoundsLeft],
                    currentPos.z
                );
            }
        }

        if (layerPosition == layerPositions.OutOfBoundsLeft)
        {
            if (currentPos.y + 0.5f > layerPositionValues[(int)layerPositions.OutOfBoundsLeft])
            {
                layerPosition = layerPositions.Right;
                transform.position = new Vector3(
                    currentPos.x,
                    layerPositionValues[(int)layerPositions.OutOfBoundsRight],
                    currentPos.z
                );
            }
        }
    }

    private void Shooting()
    {
        if (PlayerInputManager.Instance.ShootClicked)
        {
            GameObject newBullet = Instantiate(projectilePrefab, transform.position, transform.rotation);
            ProjectileScript projectileScript = newBullet.GetComponent<ProjectileScript>();
            projectileScript.AddSpeed(GameManager.Instance.horizontalSpeed + 5f);
            AudioManager.Instance.PlayShootSound();
        }
    }

    public void SpawnFireball()
    {
        Instantiate(fireballPrefab, transform.position + Vector3.right, Quaternion.identity);
    }

    private Coroutine invincibilityCoroutine;

    private void OnDestroy()
    {
        SpellManager.invincibilityEvent -= StartInvincibility;
        SpellManager.fireballEvent -= SpawnFireball;
        SpellManager.timeslowEvent -= ActivateTimeSlow;
        SpellManager.shieldEvent -= ActivateShield;
        SpellManager.swordEvent -= ActivateSword;
    }

    private void Die()
    {
        dead = true;
        GameManager.Instance.GameOver();
    }

    public void StartInvincibility()
    {
        if (invincibilityCoroutine != null)
        {
            StopCoroutine(invincibilityCoroutine);
        }

        invincibilityCoroutine = StartCoroutine(InvincibilityTimer());
    }

    IEnumerator InvincibilityTimer()
    {
        invincible = true;
        spriteRenderer.color = Color.gray;

        float warningDuration = 2f;
        float blinkInterval = 0.2f;

        if (invincibilityDuration > warningDuration)
        {
            yield return new WaitForSeconds(invincibilityDuration - warningDuration);
        }


        float elapsed = 0f;
        while (elapsed < warningDuration)
        {

            if (spriteRenderer.color == Color.gray)
                spriteRenderer.color = Color.white;
            else
                spriteRenderer.color = Color.gray;

            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }


        invincible = false;
        spriteRenderer.color = Color.white;
        invincibilityCoroutine = null;
    }

    private void OnDamaged(bool inner)
    {
        if (inner || graceTimer > 0)
        {
            Die();
        } else {
            graceTimer = gracePeriod;
        } 
    }

    public void OnCollision(Collider2D collision, bool inner)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            EnemyScript enemyScript = collision.gameObject.GetComponent<EnemyScript>();
            if (!invincible)
            {
                if (swordActive)
                {
                    enemyScript?.DestroyEnemy();
                    GameManager.Instance.AddScore(2);
                }
                else if (shieldActive)
                {
                    DeactivateShield();
                    enemyScript?.DestroyEnemy();
                    GameManager.Instance.AddScore(2);
                }
                else
                {
                    OnDamaged(inner);
                }
            }
        }
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            if (!invincible)
            {
                if (shieldActive)
                {
                    Destroy(collision.gameObject);
                    GameManager.Instance.AddScore(1);
                }
                else if (swordActive)
                {
                    DeactivateSword();
                    Destroy(collision.gameObject);
                    GameManager.Instance.AddScore(1);
                }
                else
                {
                    OnDamaged(inner);
                }
            }
        }
        if (collision.gameObject.CompareTag("SpawnChunkTrigger"))
        {
            if (!inner)
            {
                ChunkManager.Instance.SpawnChunk();
            }
        }
    }
}
