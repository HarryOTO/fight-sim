namespace FightSim.Utilities;

public class BodyPart
{
    private bool critical;
    private bool bleeds;
    private int maxHealth;
    private int health;
    // The relative size or difficulty of hitting this body part
    private float hitWeight;

    /// <summary>
    /// Creates a body part of some kind for a fighter
    /// </summary>
    /// <param name="maxHealth">Starting max health for this body part</param>
    /// <param name="hitWeight">The relative hitWeight of this body part, 1.0f by default</param>
    /// <param name="critical">Whether this body part is critical, false by default</param>
    /// <param name="bleeds">Whether this body part counts towards bleeding, true by default</param>
    public BodyPart(int maxHealth = 10, float hitWeight = 1.0f, bool critical = false, bool bleeds = true)
    {
        this.maxHealth = maxHealth;
        health = maxHealth;
        this.hitWeight = hitWeight;
        this.critical = critical;
        this.bleeds = bleeds;
    }

    public int getHealth()
    {
        return health;
    }

    public int getMaxHealth()
    {
        return maxHealth;
    }

    public float getHitWeight()
    {
        return hitWeight;
    }

    public void setHealth(int newHealth)
    {
        health = newHealth;
    }

    public void setMaxHealth(int newHealth)
    {
        maxHealth = newHealth;
    }
    /// <summary>
    /// removes health from body part
    /// </summary>
    /// <returns>Whether body part health reached 0</returns>
    
    public bool damage(int damage)
    {
        health -= damage;
        return isWorking();
    }
    public void heal(int heal)
    {
        health += heal;
    }
    /// <summary>
    /// Checks whether hp is above 0, also returned by the changeHealth method
    /// </summary>
    /// <returns>Whether hp is above 0</returns>
    public bool isWorking()
    {
        return health > 0;
    }

    /// <summary>
    /// Whether this body part not working is equivalent to death
    /// </summary>
    /// <returns>Whether this body is critical or not, determined by type</returns>
    public bool isCritical()
    {
        return critical;
    }

    public bool doesBleed()
    {
        return bleeds;
    }
}