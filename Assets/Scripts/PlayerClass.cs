using System.Collections;
using UnityEngine;

public class PlayerClass : MonoBehaviour
{
    public InventoryController inventoryController;
    public float exp, health, maxHealth, speed, resist, damageMelee, damageRange;
    public bool alive, invincible, isInDash, isDashReady, isAttacking;
    public int level;

    public event System.Action<float, float> OnHealthChanged;
    public event System.Action<float> OnExpChanged;
    public event System.Action OnPlayerDead;

    void Awake()
    {
        alive = true;

        invincible = false;
        isDashReady = true;
        isAttacking = false;

        PlayerData data = PlayerStatsController.GetPlayerStats();

        health = data.health;
        maxHealth = data.maxHealth;
        speed = data.speed;
        resist = data.resist;

        damageMelee = data.damageMelee;
        damageRange = data.damageRange;

        level = data.level;
        exp = data.exp;
    }


    public void Move()
    {
        if (!isInDash)
            transform.Translate(Vector3.ClampMagnitude(new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")), 1f) * speed * Time.deltaTime);
    }



    public void ChangeHealth(float value, Vector2 direction)
    {
        if (!invincible)
        {
            health -= value * (1f - resist);
            if (health <= 0f)
            {
                alive = false;
                OnPlayerDead?.Invoke();
            }
            OnHealthChanged?.Invoke(health, maxHealth);

            StartCoroutine(MakePlayerInvincible(20));
            StartCoroutine(GotDamaged(direction));
        }
    }

    public IEnumerator MakePlayerInvincible(int frames)
    {
        invincible = true;
        Physics2D.IgnoreLayerCollision(6, 7, true);
        for (int i = 0; i < frames; i++)
            yield return new WaitForFixedUpdate();
        invincible = false;
        Physics2D.IgnoreLayerCollision(6, 7, false);
    }

    public IEnumerator GotDamaged(Vector3 direction)
    {
        for (int i = 0; i < 5; i++)
        {
            transform.Translate(direction * 5 * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }
    }



    public void Dash()
    {
        if (isDashReady)
        {
            float axisH = Input.GetAxis("Horizontal");
            float axisV = Input.GetAxis("Vertical");
            axisH = axisH > 0 ? Mathf.Ceil(axisH) : Mathf.Floor(axisH);
            axisV = axisV > 0 ? Mathf.Ceil(axisV) : Mathf.Floor(axisV);

            Vector2 dashDirection = new Vector2(axisH, axisV).normalized;
            if (dashDirection != Vector2.zero)
                StartCoroutine(InDash(dashDirection, 20));
        }
    }

    public IEnumerator InDash(Vector3 direction, int frames)
    {
        isDashReady = false;
        isInDash = true;
        Physics2D.IgnoreLayerCollision(6, 7, true);
        for (int i = 0; i < frames; i++)
        {
            transform.Translate(direction * speed * 2 * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }
        isInDash = false;
        Physics2D.IgnoreLayerCollision(6, 7, false);
        yield return StartCoroutine(AfterDash(60));
    }

    public IEnumerator AfterDash(int frames)
    {
        for (int i = 0; i < frames; i++)
            yield return new WaitForFixedUpdate();
        isDashReady = true;
    }



    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Experience")
        {
            GetExp(int.Parse(collision.name));
            Destroy(collision.gameObject);
        }
        else if (collision.tag == "Health")
        {
            health += maxHealth * 0.1f;
            if (health > maxHealth) health = maxHealth;
            OnHealthChanged?.Invoke(health, maxHealth);
            Destroy(collision.gameObject);
        }
        else if (collision.tag == "Item")
        {
             if (inventoryController.InventoryAddItem(collision.GetComponent<ItemDropped>().itemData))
                Destroy(collision.gameObject);
        }
    }

    public void GetUpgrade(string name)
    {
        switch (name)
        {
            case "speed":
                speed *= 1.1f;
                break;
            case "maxHealth":
                maxHealth *= 1.1f;
                OnHealthChanged?.Invoke(health, maxHealth);
                break;
            case "damageMelee":
                damageMelee *= 1.1f;
                break;
            case "damageRange":
                damageRange *= 1.1f;
                break;
        }
    }

    public void GetExp(float value)
    {
        exp += value;
        OnExpChanged?.Invoke(exp);
    }

    
    public float GetPlayerExp()
    {
        return exp;
    }
}
