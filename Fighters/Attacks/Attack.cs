namespace FightSim.Fighters.Attacks;

public interface Attack
{
    public int getDamage(bool crit = false, bool glancing = false);
    public float getEndLag();
    public float getAttackSpeed();
    public float getAttackWeight();
}