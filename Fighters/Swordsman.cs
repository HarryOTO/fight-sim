using FightSim.Utilities;
using FightSim.Fighters.Attacks;
using System.Numerics;

namespace FightSim.Fighters;

public class Swordsman : Fighter
{
    private int armorClass;
    private float speed;
    private float range;
    private Vector2 pos;
    private int proficiency;
    private List<BodyPart> bodyParts = new List<BodyPart>();
    private List<Attack> attacks = new List<Attack>();

    private float blood = 100.0f;
    private bool gotHit = false;
    private float bleedAmount = 0.0f;
    private bool alive = true;
    private Fighter? target;
    private float attackInterval = 1.0f;   // seconds between swings
    private float attackTimer = 0.0f;

    public Swordsman(float xPos, float yPos, int armorClass, float speed, float range, int proficiency = 0)
    {
        pos = new Vector2(xPos, yPos);
        this.armorClass = armorClass;
        this.speed = speed;
        this.range = range;
        this.proficiency = proficiency;

        bodyParts.Add(new BodyPart(5, 0.5f, true));
        bodyParts.Add(new BodyPart(20, 2.0f, true));
        bodyParts.Add(new BodyPart());
        bodyParts.Add(new BodyPart());
        bodyParts.Add(new BodyPart());
        bodyParts.Add(new BodyPart());

        attacks.Add(new SwordSwing());
        attacks.Add(new SwordImpale());
    }

    public bool isAlive() => alive;
    public Fighter? getTarget() => target;
    public void setTarget(Fighter? t) => target = t;

    public void attack(Fighter target)
    {
        attackTimer = attackInterval;
        int roll = Roller.roll();

        // critical fail: target gets a counterattack
        if (roll == 1)
        {
            target.attack(this);
            return;
        }
        // critical success
        if (roll == 20)
        {
            target.getHitBodyPart().damage(Fighter.RandomAttack(attacks).getDamage(true));
            return;
        }

        if (bodyParts[2].isWorking() && bodyParts[3].isWorking())
        {
            roll += proficiency; // add proficiency modifier
        } 
        else
        {
            roll -= 5; // harder to hit missing an arm
        }

        if (roll >= armorClass)
        {
            target.getHitBodyPart().damage(Fighter.RandomAttack(attacks).getDamage());
        }

        // scratch
        if (roll >= armorClass - 3)
        {
            target.getHitBodyPart().damage(Fighter.RandomAttack(attacks).getDamage(false, true));
        }

    }

    public int getArmorClass()
    {
        return armorClass;
    }

    public BodyPart getHitBodyPart()
    {
        gotHit = true;
        return Fighter.RandomBodyPart(bodyParts);
    }

    public Vector2 getPosition()
    {
        return pos;
    }

    public float getRange()
    {
        return range;
    }

    public float getSpeed()
    {
        if (bodyParts[4].isWorking() && bodyParts[5].isWorking())
        {
            return speed;
        }
        return speed / 10;
    }
    public bool canAttack() => attackTimer <= 0.0f;

    public void move(Vector2 movement)
    {
        pos += movement;
    }

    public void setPosition(Vector2 pos)
    {
        this.pos = pos;
    }

    public bool update(float dt)
    {
        attackTimer = float.Max(0.0f, attackTimer - dt);

        // alive detection
        if (gotHit)
        {
            if (proficiency != -3 && !bodyParts[2].isWorking() || !bodyParts[3].isWorking())
            {
                proficiency = -3;
            }
            if (speed != 3.0f && !bodyParts[4].isWorking() || !bodyParts[5].isWorking())
            {
                speed = 3.0f;
            }
            bleedAmount = 0.0f;
            foreach (BodyPart part in bodyParts) {
                if (part.isCritical() && !part.isWorking())
                {
                    alive = false;
                    return false;
                }
                if (part.doesBleed())
                {
                    bleedAmount += dt * float.Max(0.0f, (float)part.getHealth() / part.getMaxHealth());
                } 
            }
            gotHit = false;
        }
        
        blood -= bleedAmount;
        alive = blood > 0;
        return alive;

    }

    static public Swordsman newDefaultSwordsman(float xPos, float yPos)
    {
        return new Swordsman(xPos, yPos, 14, 20.0f, 20.0f);
    }

    static public Swordsman newExperiencedSwordsman(float xPos, float yPos)
    {
        return new Swordsman(xPos, yPos, 16, 25.0f, 25.0f, 2);
    }
}