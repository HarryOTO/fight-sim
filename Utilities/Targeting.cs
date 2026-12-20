using System.Numerics;
using FightSim.Fighters;

namespace FightSim.Utilities;

public static class Targeting
{
    // 'initial' lets you include a lone extra candidate (the player) without building a combined list
    public static Fighter? Nearest(Vector2 from, List<Fighter> candidates, Fighter? initial = null)
    {
        Fighter? best = initial;
        float bestSq = initial != null ? Vector2.DistanceSquared(from, initial.getPosition()) : float.MaxValue;
        for (int i = 0; i < candidates.Count; i++)
        {
            float d = Vector2.DistanceSquared(from, candidates[i].getPosition());
            if (d < bestSq) { bestSq = d; best = candidates[i]; }
        }
        return best;
    }
}