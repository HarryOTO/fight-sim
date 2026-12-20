namespace FightSim.Fighters.Attacks;
using FightSim.Utilities;

public class SwordImpale : Attack
{
    private Roll damage;
    private float weight;
    private float speed;
    private float endLag;
    public SwordImpale(int dmgModifier = 2, float weight = 0.33f, float speed = 0.5f, float endLag = 0.5f)
    {
        damage = new Roll(1, 10, dmgModifier);
        this.weight = weight;
        this.speed = speed;
        this.endLag = endLag;
    }

    public int getDamage(bool crit = false, bool glancing = false)
    {
        if (glancing)
        {
            return Roller.roll(4);
        }
        return damage.roll() + (crit ? damage.roll() : 0);
    }

    public float getAttackSpeed()
    {
        return speed;
    }

    public float getAttackWeight()
    {
        return weight;
    }

    public float getEndLag()
    {
        return endLag;
    }
}