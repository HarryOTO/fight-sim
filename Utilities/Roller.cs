using System.Globalization;

namespace FightSim.Utilities;

public record Roll
{
    private int num;
    private int sides;
    private int modifier;
    public Roll(int num, int sides, int modifier)
    {
        this.num = num;
        this.sides = sides;
        this.modifier = modifier;
    }
    public int roll()
    {
        return Roller.roll(sides, num) + modifier;
    }

}
public static class Roller
{
    private readonly static Random rand = new Random();

    public static int roll(int sides = 20)
    {
        return (int)(rand.NextSingle() * sides + 1);
    }

    public static int roll(int num, int sides)
    {
        int total = 0;
        for (int i = 0; i < num; i++)
        {
            total += roll(sides);
        }
        return total;
    }
}