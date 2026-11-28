namespace FlappyBird;

internal sealed class Gate(float x, float center)
{
    public float X = x;
    public float Center = center;
    public bool Counted;
}

internal sealed class Flight
{
    public const int Width = 800, Ground = 420, BirdX = 144, Radius = 14;
    public const int GateWidth = 62, HalfGap = 80;
    public List<Gate> Gates { get; } = [];
    public float Y { get; private set; }
    public float Velocity { get; private set; }
    public int Score { get; private set; }
    public bool Running { get; private set; }
    public bool Over { get; private set; }

    public void Reset()
    {
        Gates.Clear();
        Gates.Add(new Gate(455, 211));
        Gates.Add(new Gate(730, 235));
        Y = 210;
        Velocity = 0;
        Score = 0;
        Running = true;
        Over = false;
    }

    public void Flap()
    {
        if (!Running && !Over) Reset();
        if (Running) Velocity = -325;
    }

    public void Tick(float seconds)
    {
        if (!Running) return;
        Velocity += 880 * seconds;
        Y += Velocity * seconds;
        foreach (var gate in Gates) gate.X -= 185 * seconds;
        if (Y + Radius >= Ground || Y - Radius <= 0 || Gates.Any(g =>
            BirdX + Radius >= g.X && BirdX - Radius <= g.X + GateWidth &&
            (Y - Radius <= g.Center - HalfGap || Y + Radius >= g.Center + HalfGap)))
        {
            Running = false;
            Over = true;
            return;
        }

        foreach (var gate in Gates)
        {
            if (gate.Counted || gate.X + GateWidth >= BirdX - Radius) continue;
            gate.Counted = true;
            Score++;
        }

        if (Gates[0].X < -GateWidth)
        {
            Gates.RemoveAt(0);
            Gates.Add(new Gate(Gates[^1].X + 275, Random.Shared.Next(165, 265)));
        }
    }
}
