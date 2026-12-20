using System.Numerics;
using FightSim.Utilities;

namespace FightSim.Spells;

public class IceBolt
{
    private Vector2 Position;
    private Vector2 Direction;
    private float Speed;
    private Roll Damage;

    public IceBolt(Vector2 position, Vector2 direction, float speed, Roll damage)
    {
        Position = position;
        Direction = direction;
        Speed = speed;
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

    public void move(float dt)
    {
        Position += Direction * Speed * dt;
    }
}