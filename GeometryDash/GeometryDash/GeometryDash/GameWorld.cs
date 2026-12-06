namespace GeometryDash;

public sealed class Particle
{
    public double X, Y, VX, VY, Life;
}

public enum GameMode { Cube, Ship }

public sealed class GameWorld
{
    // World units: 1 tile = 32 units (same as the sprites).
    public const double Tile = 32;
    public const double Size = 32;
    public const double Speed = 290;        // base horizontal units / second (multiplied by SpeedMul)
    public const double Gravity = 2600;
    public const double JumpVelocity = 640;
    public const double MaxFall = 1000;
    public const double FloorY = Level.Rows * Tile;
    private const double Eps = 0.01;

    // Ship physics: hold = accelerate up, release = accelerate down.
    public const double ShipUp = 1900;
    public const double ShipDown = 1500;
    public const double ShipMaxUp = 380;
    public const double ShipMaxDown = 420;

    private readonly Level _level;
    private readonly Random _rng = new();
    private readonly HashSet<Portal> _usedPortals = new();

    public double X, Y, VelY, Angle;
    public bool OnGround, Dead, Won;
    public double DeadTime;
    public int Attempt;
    public GameMode Mode;
    public double SpeedMul = 1.0;
    public double Time;                     // seconds since the start of this attempt
    public readonly List<Particle> Particles = new();

    public Level Level => _level;
    public double Progress => Math.Clamp(X / _level.FinishX, 0, 1);

    public GameWorld(Level level)
    {
        _level = level;
        Reset();
    }

    public void Reset()
    {
        Attempt++;
        X = 4 * Tile;
        Y = FloorY - Size;
        VelY = 0;
        Angle = 0;
        OnGround = true;
        Dead = false;
        Won = false;
        DeadTime = 0;
        Time = 0;
        Mode = GameMode.Cube;
        SpeedMul = 1.0;
        _usedPortals.Clear();
        Particles.Clear();
    }

    public void Update(double dt, bool jumpHeld)
    {
        // Particles always animate
        for (int i = Particles.Count - 1; i >= 0; i--)
        {
            var p = Particles[i];
            p.Life -= dt;
            if (p.Life <= 0) { Particles.RemoveAt(i); continue; }
            p.VY += 1800 * dt;
            p.X += p.VX * dt;
            p.Y += p.VY * dt;
        }

        if (Dead) { DeadTime += dt; return; }
        if (Won) return;

        Time += dt;

        // Jump (cube only - the ship is steered continuously)
        if (Mode == GameMode.Cube && OnGround && jumpHeld)
        {
            VelY = -JumpVelocity;
            OnGround = false;
        }

        // ---- Horizontal ----
        X += Speed * SpeedMul * dt;

        if (X >= _level.FinishX)
        {
            Won = true;
            return;
        }

        if (TryGetSolidOverlap(X, Y, out double highestTop, out _))
        {
            // Tiny ledge forgiveness: if we only clipped the top few units, pop up onto it.
            if (Y + Size - highestTop <= 6 && VelY >= 0)
            {
                Y = highestTop - Size;
                VelY = 0;
                OnGround = true;
            }
            else
            {
                Die();
                return;
            }
        }

        CheckPortals();

        // ---- Vertical + rotation ----
        if (Mode == GameMode.Cube) UpdateCube(dt);
        else UpdateShip(dt, jumpHeld);
        if (Dead) return;

        // ---- Spikes ----
        if (TouchesSpike())
        {
            Die();
        }
    }

    private void UpdateCube(double dt)
    {
        double prevBottom = Y + Size;
        VelY = Math.Min(VelY + Gravity * dt, MaxFall);
        Y += VelY * dt;
        OnGround = false;

        if (Y + Size >= FloorY)
        {
            Y = FloorY - Size;
            VelY = 0;
            OnGround = true;
        }
        else if (TryGetSolidOverlap(X, Y, out double top, out _))
        {
            if (VelY >= 0 && prevBottom <= top + 0.5)
            {
                Y = top - Size;
                VelY = 0;
                OnGround = true;
            }
            else
            {
                Die(); // hit the underside of a block
                return;
            }
        }

        if (OnGround)
        {
            Angle = Math.Round(Angle / 90.0) * 90.0;
        }
        else
        {
            Angle += 440 * dt;
        }
    }

    private void UpdateShip(double dt, bool held)
    {
        double prevTop = Y;
        double prevBottom = Y + Size;

        VelY += (held ? -ShipUp : ShipDown) * dt;
        VelY = Math.Clamp(VelY, -ShipMaxUp, ShipMaxDown);
        Y += VelY * dt;
        OnGround = false;

        if (Y < 0)
        {
            Y = 0;
            if (VelY < 0) VelY = 0;
        }

        if (Y + Size >= FloorY)
        {
            Y = FloorY - Size;
            if (VelY > 0) VelY = 0;
            OnGround = true;
        }
        else if (TryGetSolidOverlap(X, Y, out double top, out double bottom))
        {
            if (VelY >= 0 && prevBottom <= top + 0.5)
            {
                // slide along the top of a block
                Y = top - Size;
                VelY = 0;
                OnGround = true;
            }
            else if (VelY < 0 && prevTop >= bottom - 0.5)
            {
                // bump against the underside of a block / ceiling
                Y = bottom;
                VelY = 0;
            }
            else
            {
                Die(); // flew into the side of a block
                return;
            }
        }

        // Nose follows the vertical velocity.
        double target = Math.Atan2(VelY, Speed * SpeedMul) * 180.0 / Math.PI;
        Angle += (target - Angle) * Math.Min(1.0, dt * 14);
    }

    private void CheckPortals()
    {
        foreach (var p in _level.Portals)
        {
            if (_usedPortals.Contains(p)) continue;
            if (X < p.CenterX + 12 && X + Size > p.CenterX - 12 && Y < p.Bottom && Y + Size > p.Top)
            {
                _usedPortals.Add(p);
                switch (p.Kind)
                {
                    case PortalKind.Ship:
                        Mode = GameMode.Ship;
                        Angle = 0;
                        break;
                    case PortalKind.Cube:
                        Mode = GameMode.Cube;
                        Angle = 0;
                        break;
                    case PortalKind.Speed:
                        SpeedMul = p.Value;
                        break;
                }
            }
        }
    }

    /// <summary>
    /// Checks for overlap with solid blocks. highestTop = smallest y among the overlapped tiles' top edges,
    /// lowestBottom = largest y among their bottom edges.
    /// </summary>
    private bool TryGetSolidOverlap(double px, double py, out double highestTop, out double lowestBottom)
    {
        highestTop = double.MaxValue;
        lowestBottom = double.MinValue;
        int count = 0;
        int x0 = (int)Math.Floor((px + Eps) / Tile);
        int x1 = (int)Math.Floor((px + Size - Eps) / Tile);
        int r0 = (int)Math.Floor((py + Eps) / Tile);
        int r1 = (int)Math.Floor((py + Size - Eps) / Tile);

        for (int x = x0; x <= x1; x++)
            for (int r = r0; r <= r1; r++)
            {
                var t = _level.Get(x, r);
                if (t is TileType.Block1 or TileType.Block2 or TileType.Block3)
                {
                    count++;
                    double tileTop = r * Tile;
                    double tileBottom = tileTop + Tile;
                    if (tileTop < highestTop) highestTop = tileTop;
                    if (tileBottom > lowestBottom) lowestBottom = tileBottom;
                }
            }
        return count > 0;
    }

    private bool TouchesSpike()
    {
        // Player hit box is slightly smaller than the sprite.
        const double inset = 5;
        double pl = X + inset, pr = X + Size - inset, pt = Y + inset, pb = Y + Size - inset;

        int x0 = (int)Math.Floor(X / Tile);
        int x1 = (int)Math.Floor((X + Size) / Tile);
        int r0 = (int)Math.Floor(Y / Tile);
        int r1 = (int)Math.Floor((Y + Size) / Tile);

        for (int x = x0; x <= x1; x++)
            for (int r = r0; r <= r1; r++)
            {
                var t = _level.Get(x, r);
                double st, sb;
                if (t == TileType.Spike) { st = r * Tile + 12; sb = r * Tile + Tile; }         // narrow, lower part of the tile
                else if (t == TileType.SpikeDown) { st = r * Tile; sb = r * Tile + 20; }       // narrow, upper part of the tile
                else continue;
                double sl = x * Tile + 11, sr = x * Tile + 21;
                if (pl < sr && pr > sl && pt < sb && pb > st) return true;
            }
        return false;
    }

    private void Die()
    {
        Dead = true;
        DeadTime = 0;
        for (int i = 0; i < 18; i++)
        {
            double a = _rng.NextDouble() * Math.PI * 2;
            double s = 150 + _rng.NextDouble() * 350;
            Particles.Add(new Particle
            {
                X = X + Size / 2,
                Y = Y + Size / 2,
                VX = Math.Cos(a) * s,
                VY = Math.Sin(a) * s - 150,
                Life = 0.5 + _rng.NextDouble() * 0.4
            });
        }
    }
}
