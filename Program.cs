using Raylib_cs;
using FightSim.Fighters;
using System.Numerics;
using FightSim.Spells;
using FightSim.Utilities;

// Initialization
List<Fighter> enemies = [Swordsman.newDefaultSwordsman(150, 150)];
List<Fighter> minions = [];          // raised undead; the player is NOT in this list
List<Vector2> corpses = [];
Fighter player = new Swordsman(1000, 600, 13, 50, 20);

List<IceBolt> iceBolts = new List<IceBolt>();
FireBall fire = null;

long frame = 0;
const int RetargetInterval = 15;     // frames between re-scans per fighter
const float RaiseRadius = 150f;
const int MaxCorpses = 1000;

bool playerDead = false;
double LastSpawnTime = 0.0;
int Kills = 0;

Random Rand = new Random();

Raylib.InitWindow(2000, 1200, "FightSim");
Raylib.SetTargetFPS(60);

while (!Raylib.WindowShouldClose())
{
    frame++;
    float dt = Raylib.GetFrameTime();

    if (!playerDead) 
    {
        // player control
        Vector2 direction = new Vector2(0.0f, 0.0f);
        if (Raylib.IsKeyDown(KeyboardKey.W)) direction.Y -= 1.0f;
        if (Raylib.IsKeyDown(KeyboardKey.A)) direction.X -= 1.0f;
        if (Raylib.IsKeyDown(KeyboardKey.S)) direction.Y += 1.0f;
        if (Raylib.IsKeyDown(KeyboardKey.D)) direction.X += 1.0f;
        if (Raylib.IsMouseButtonPressed(MouseButton.Left)) 
            iceBolts.Add(new IceBolt(player.getPosition(), Vector2.Normalize(Raylib.GetMousePosition() - player.getPosition()), 50, new Roll(2, 4, 2)));
        if (fire == null && Raylib.IsKeyPressed(KeyboardKey.Space)) fire = new FireBall(Raylib.GetMousePosition(), new Roll(6, 8, 0));

        if (direction.X != 0.0f || direction.Y != 0.0f) 
        {
            player.move(Vector2.Normalize(direction) * player.getSpeed() * dt);
        }

        if (Raylib.IsKeyPressed(KeyboardKey.R))
        {
            Vector2 m = Raylib.GetMousePosition();
            for (int i = corpses.Count - 1; i >= 0; i--)
            {
                if (Vector2.DistanceSquared(corpses[i], m) < RaiseRadius * RaiseRadius)
                {
                    minions.Add(Swordsman.newDefaultSwordsman(corpses[i].X, corpses[i].Y));
                    corpses.RemoveAt(i);
                }
            }
        }
    }

    if (!player.update(dt)) playerDead = true;

    for (int i = iceBolts.Count - 1; i >= 0; i--)
    {
        iceBolts[i].move(dt);
        foreach (Fighter enemy in enemies)
        {
            if ((iceBolts[i].getPosition() - enemy.getPosition()).LengthSquared() < 100) 
            {
                enemy.getHitBodyPart().damage(iceBolts[i].getDamage());
                iceBolts.RemoveAt(i);
                break;
            }
        }
    }

    if (fire != null && fire.update(dt))
    {
        foreach (Fighter enemy in enemies)
        {
            if ((fire.getPosition() - enemy.getPosition()).LengthSquared() < 10000) enemy.getHitBodyPart().damage(fire.getDamage());
        }
        fire = null;
    }

    // enemy control
    UpdateGroup(enemies, minions, playerDead ? null : player, dt, frame, dead =>
    {
        Kills++;
        if (corpses.Count >= MaxCorpses) corpses.RemoveAt(0);
        corpses.Add(dead.getPosition());
    });
    UpdateGroup(minions, enemies, null, dt, frame, null);

    if (Raylib.GetTime() - LastSpawnTime > 5)
    {
        int x = Rand.Next(1800) + 100;
        int y = Rand.Next(1000) + 100;
        for (int i = 0; i <= Raylib.GetTime() / 10; i++)
        {
            enemies.Add(Swordsman.newDefaultSwordsman(x += Rand.Next(100) - 50, y += Rand.Next(100) - 50));
        }
        LastSpawnTime = Raylib.GetTime();
    }

    // drawing
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.LightGray);
    Raylib.DrawText("Enemies: " + enemies.Count, 20, 20, 24, Color.Black);
    Raylib.DrawText("Kills: " + Kills, 20, 40, 24, Color.Black);

    if (fire != null) Raylib.DrawCircleV(fire.getPosition(), 100, Color.Maroon);
    foreach(IceBolt s in iceBolts) Raylib.DrawCircleV(s.getPosition(), 5, Color.DarkBlue);
    foreach (Vector2 c in corpses) Raylib.DrawCircleV(c, 4, Color.DarkGray);
    foreach(Fighter f in enemies) Raylib.DrawCircleV(f.getPosition(), 10, Color.Red);
    foreach (Fighter m in minions) Raylib.DrawCircleV(m.getPosition(), 10, Color.Green);

    if (!playerDead) Raylib.DrawCircleV(player.getPosition(), 10, Color.Blue);
    else Raylib.DrawText("YOU DIED", 850, 560, 60, Color.Red);

    Raylib.EndDrawing();
}

Raylib.CloseWindow();

void UpdateGroup(List<Fighter> group, List<Fighter> foes, Fighter? extraFoe,
                 float dt, long frame, Action<Fighter>? onDeath)
{
    for (int i = group.Count - 1; i >= 0; i--)
    {
        Fighter f = group[i];
        if (!f.update(dt))
        {
            onDeath?.Invoke(f);
            group.RemoveAt(i);
            continue;
        }

        Fighter? t = f.getTarget();
        if (t == null || !t.isAlive() || (frame + i) % RetargetInterval == 0)
        {
            t = Targeting.Nearest(f.getPosition(), foes, extraFoe);
            f.setTarget(t);
        }
        if (t == null) continue;

        Vector2 toTarget = t.getPosition() - f.getPosition();
        float range = f.getRange();
        if (toTarget.LengthSquared() > range * range)
            f.move(Vector2.Normalize(toTarget) * f.getSpeed() * dt);
        else if (f.canAttack())
            f.attack(t);
    }
}