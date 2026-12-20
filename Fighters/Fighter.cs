using System.Diagnostics;
using FightSim.Utilities;
using FightSim.Fighters.Attacks;
using System.Numerics;

namespace FightSim.Fighters;
public interface Fighter
{
    public bool isAlive();
    public bool canAttack();
    public Fighter? getTarget();
    public void setTarget(Fighter? target);
    private static Random rand = new Random();
    public void attack(Fighter target);
    public bool update(float dt);
    public BodyPart getHitBodyPart();
    public int getArmorClass();
    public float getSpeed();
    public float getRange();
    public void setPosition(Vector2 pos);
    public Vector2 getPosition();
    public void move(Vector2 movement);
    protected static BodyPart RandomBodyPart(List<BodyPart> possibleTargets)
    {
        float totalWeight = 0.0f;
        foreach (BodyPart part in possibleTargets)
        {
            if (part.isWorking())
            {
                totalWeight += part.getHitWeight();
            }
        }
        if (!(totalWeight > 0.0f) )
        {
            return possibleTargets.First();
        }
        float hit = rand.NextSingle() * totalWeight;
        foreach (BodyPart part in possibleTargets)
        {
            hit -= part.getHitWeight();
            if (hit < 0)
            {
                return part;
            }
        }
        throw new UnreachableException("Should be impossible to not return a part with RandomBodyPart");
    }
    protected static Attack RandomAttack(List<Attack> possibleAttacks)
    {
        float totalWeight = 0.0f;
        foreach (Attack attack in possibleAttacks)
        {
            totalWeight += attack.getAttackWeight();
        }
        if (!(totalWeight > 0.0f) )
        {
            return possibleAttacks.First();
        }
        float hit = rand.NextSingle() * totalWeight;
        foreach (Attack attack in possibleAttacks)
        {
            hit -= attack.getAttackWeight();
            if (hit < 0)
            {
                return attack;
            }
        }
        throw new UnreachableException("Should be impossible to not return a part with RandomBodyPart");
    }
}