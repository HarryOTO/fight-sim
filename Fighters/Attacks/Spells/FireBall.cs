using System.Numerics;
using FightSim.Utilities;

namespace FightSim.Spells;

public class FireBall
{
    private Vector2 Position;
    private float Time;
    private Roll Damage;

    public FireBall(Vector2 position, Roll damage)
    {
        Position = position;
        Damage = damage;
    }

    public Vector2 getPosition()
    {
        return Position;
    }

    public int getDamage()
    {
        return Damage.roll();
    }

    public bool update(float dt)
    {
        Time += dt;
        return Time >= 2.5;
    }
}