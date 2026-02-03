public class PlayerData
{
    public float health;
    public float maxHealth;
    public float speed;
    public float resist;
    public float damageMelee;
    public float damageRange;

    public float exp;
    public int level;

    public PlayerData()
    {
        health = 100;
        maxHealth = 100;
        speed = 10;
        resist = 0;
        damageMelee = 1;
        damageRange = 1;
        
        exp = 0;
        level = 1;
    }
}
