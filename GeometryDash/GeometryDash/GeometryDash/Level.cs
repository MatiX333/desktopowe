namespace GeometryDash;

public enum TileType { Empty, Block1, Block2, Block3, Spike, SpikeDown }

public enum PortalKind { Ship, Cube, Speed }

/// <summary>A portal. TileX is the tile column, Height the bottom edge counted in tiles above the floor (portal is 3 tiles tall).</summary>
public sealed class Portal
{
    public int TileX { get; init; }
    public int Height { get; init; }
    public PortalKind Kind { get; init; }
    public double Value { get; init; }          // speed multiplier for PortalKind.Speed

    public const int Rows = 3;
    public double CenterX => (TileX + 0.5) * GameWorld.Tile;
    public double Top => GameWorld.FloorY - (Height + Rows) * GameWorld.Tile;
    public double Bottom => Top + Rows * GameWorld.Tile;
}

/// <summary>
/// Tile grid. Grid[x, r]: r = 0 is the top row, r = Rows-1 is the row sitting on the floor.
/// Builder methods take "height" counted upwards from the floor (0 = first tile above floor).
/// </summary>
public sealed class Level
{
    public const int Rows = 11;
    public int Width { get; }
    public TileType[,] Grid { get; }
    public List<Portal> Portals { get; } = new();

    public Level(int width)
    {
        Width = width;
        Grid = new TileType[width, Rows];
    }

    public TileType Get(int x, int r)
    {
        if (x < 0 || x >= Width || r < 0 || r >= Rows) return TileType.Empty;
        return Grid[x, r];
    }

    private void Set(int x, int h, TileType t)
    {
        int r = Rows - 1 - h;
        if (x >= 0 && x < Width && r >= 0 && r < Rows) Grid[x, r] = t;
    }

    /// <summary>A solid pillar standing on the floor, 'count' tiles tall, 'width' tiles wide.</summary>
    public void Pillar(int x, int width, int count)
    {
        for (int i = 0; i < width; i++)
            for (int h = 0; h < count; h++)
                Set(x + i, h, TileType.Block1);
    }

    /// <summary>A solid block hanging from the ceiling (top of the screen), 'count' tiles tall.</summary>
    public void Hang(int x, int width, int count)
    {
        for (int i = 0; i < width; i++)
            for (int k = 0; k < count; k++)
                Set(x + i, Rows - 1 - k, TileType.Block1);
    }

    /// <summary>One spike, standing on top of a stack that is 'onTop' tiles tall (0 = on the floor).</summary>
    public void Spike(int x, int onTop = 0) => Set(x, onTop, TileType.Spike);

    /// <summary>One spike pointing down, hanging 'fromTop' tiles below the ceiling row (0 = in the very top row).</summary>
    public void SpikeDown(int x, int fromTop = 0) => Set(x, Rows - 1 - fromTop, TileType.SpikeDown);

    public void ShipPortal(int x, int height = 0) =>
        Portals.Add(new Portal { TileX = x, Height = height, Kind = PortalKind.Ship });

    public void CubePortal(int x, int height = 0) =>
        Portals.Add(new Portal { TileX = x, Height = height, Kind = PortalKind.Cube });

    /// <summary>Changes the scroll speed: 1.4 = faster, 1.0 = normal, 0.8 = slower.</summary>
    public void SpeedPortal(int x, double multiplier, int height = 0) =>
        Portals.Add(new Portal { TileX = x, Height = height, Kind = PortalKind.Speed, Value = multiplier });

    public static Level Build()
    {
        var l = new Level(1162);

        // PART 1: cube warm-up
        l.Spike(18);
        l.Spike(28);
        l.Spike(37);
        l.Spike(38);
        l.Pillar(48, 3, 1);
        l.Spike(58);
        l.Spike(66);
        l.Spike(67);
        l.Pillar(76, 4, 1);
        l.Pillar(80, 4, 2);
        l.Spike(90);
        l.Spike(98);
        l.Spike(99);

        // triple spike + hops
        l.Spike(110);
        l.Spike(111);
        l.Spike(112);
        l.Pillar(122, 2, 1);
        l.Spike(128);
        l.Pillar(134, 2, 1);
        l.Pillar(145, 3, 2);
        l.Spike(151);
        l.Spike(160);
        l.Spike(166);
        l.Pillar(176, 6, 1);
        l.Spike(178, 1);
        l.Spike(181, 1);
        l.Pillar(194, 2, 2);

        // PART 2: ship portal + flight
        l.ShipPortal(206, 0);
        l.Hang(206, 191, 1);
        l.Pillar(224, 2, 1);
        l.Hang(224, 2, 4);
        l.Pillar(236, 2, 3);
        l.Hang(236, 2, 2);
        l.Pillar(248, 3, 5);
        l.Hang(248, 3, 1);
        l.Pillar(260, 2, 2);
        l.Hang(260, 2, 4);
        l.Pillar(272, 2, 4);
        l.Hang(272, 2, 2);
        l.Spike(283);
        l.Spike(284);
        l.Spike(285);
        l.Spike(286);
        l.Spike(287);
        l.Spike(288);
        l.Spike(289);
        l.Hang(283, 7, 4);
        l.Pillar(300, 2, 6);
        l.Hang(300, 2, 1);
        l.Pillar(312, 2, 1);
        l.Hang(312, 2, 6);
        l.Pillar(324, 2, 3);
        l.Hang(324, 2, 4);
        l.Pillar(336, 2, 2);
        l.Hang(336, 2, 4);
        l.Pillar(342, 2, 3);
        l.Hang(342, 2, 3);
        l.Pillar(348, 2, 4);
        l.Hang(348, 2, 2);
        l.Pillar(354, 2, 3);
        l.Hang(354, 2, 3);
        l.Pillar(360, 2, 2);
        l.Hang(360, 2, 4);
        l.SpikeDown(370, 1);
        l.SpikeDown(371, 1);
        l.SpikeDown(372, 1);
        l.SpikeDown(373, 1);
        l.SpikeDown(374, 1);
        l.SpikeDown(375, 1);
        l.Spike(380);
        l.Spike(381);
        l.Spike(382);
        l.Spike(383);
        l.Spike(384);
        l.Pillar(394, 1, 3);
        l.Hang(394, 1, 5);
        l.CubePortal(394, 3);

        // PART 3: cube again
        l.Spike(410);
        l.Spike(411);
        l.Spike(419);
        l.Pillar(428, 3, 1);
        l.Spike(433);
        l.Pillar(442, 2, 1);
        l.Pillar(444, 2, 2);
        l.Spike(449);
        l.Spike(458);
        l.Spike(459);
        l.Spike(460);
        l.Spike(468);
        l.Pillar(476, 5, 1);
        l.Spike(478, 1);
        l.Pillar(486, 3, 2);
        l.Spike(496);
        l.Spike(502);
        l.Spike(508);
        l.Pillar(518, 2, 1);
        l.Pillar(523, 2, 1);
        l.Pillar(528, 2, 2);
        l.Spike(537);
        l.Spike(538);

        // PART 4: speed portal x1.4, fast cube
        l.SpeedPortal(548, 1.4, 0);
        l.Spike(566);
        l.Spike(579);
        l.Spike(592);
        l.Spike(593);
        l.Pillar(606, 3, 1);
        l.Spike(615);
        l.Pillar(626, 4, 1);
        l.Pillar(630, 4, 2);
        l.Spike(644);
        l.Spike(657);
        l.Spike(658);
        l.Pillar(670, 2, 1);
        l.Spike(678);
        l.Spike(690);
        l.Spike(691);
        l.Spike(692);

        // PART 5: fast ship, slow-down portal, ship at normal speed
        l.ShipPortal(706, 0);
        l.Hang(706, 296, 1);
        l.Pillar(724, 2, 2);
        l.Hang(724, 2, 3);
        l.Pillar(740, 2, 4);
        l.Hang(740, 2, 1);
        l.Pillar(756, 2, 1);
        l.Hang(756, 2, 4);
        l.Pillar(772, 3, 3);
        l.Hang(772, 3, 3);
        l.Pillar(788, 2, 5);
        l.Hang(788, 2, 1);
        l.Pillar(804, 2, 2);
        l.Hang(804, 2, 4);
        l.Spike(820);
        l.Spike(821);
        l.Spike(822);
        l.Spike(823);
        l.Spike(824);
        l.Spike(825);
        l.Hang(820, 6, 4);
        l.Pillar(842, 1, 3);
        l.Hang(842, 1, 5);
        l.SpeedPortal(842, 1.0, 3);
        l.Pillar(860, 2, 3);
        l.Hang(860, 2, 3);
        l.Pillar(870, 2, 1);
        l.Hang(870, 2, 5);
        l.Pillar(880, 2, 5);
        l.Hang(880, 2, 1);
        l.Pillar(890, 3, 2);
        l.Hang(890, 3, 4);
        l.Pillar(900, 2, 4);
        l.Hang(900, 2, 3);
        l.Pillar(910, 2, 1);
        l.Hang(910, 2, 6);
        l.Pillar(920, 2, 5);
        l.Hang(920, 2, 2);
        l.Pillar(930, 2, 2);
        l.Hang(930, 2, 5);
        l.Pillar(940, 2, 6);
        l.Hang(940, 2, 1);
        l.SpikeDown(952, 1);
        l.SpikeDown(953, 1);
        l.SpikeDown(954, 1);
        l.SpikeDown(955, 1);
        l.SpikeDown(956, 1);
        l.SpikeDown(957, 1);
        l.Spike(962);
        l.Spike(963);
        l.Spike(964);
        l.Spike(965);
        l.Spike(966);
        l.Pillar(975, 2, 2);
        l.Hang(975, 2, 4);
        l.Pillar(985, 2, 5);
        l.Hang(985, 2, 1);
        l.Pillar(1000, 1, 4);
        l.Hang(1000, 1, 4);
        l.CubePortal(1000, 4);

        // PART 6: final cube run
        l.Spike(1018);
        l.Spike(1019);
        l.Spike(1029);
        l.Pillar(1038, 3, 1);
        l.Spike(1043);
        l.Spike(1044);
        l.Pillar(1054, 2, 1);
        l.Pillar(1056, 2, 2);
        l.Spike(1062);
        l.Spike(1072);
        l.Spike(1073);
        l.Spike(1074);
        l.Spike(1082);
        l.Pillar(1092, 6, 1);
        l.Spike(1094, 1);
        l.Spike(1097, 1);
        l.Spike(1108);
        l.Spike(1114);
        l.Spike(1120);
        l.Pillar(1128, 3, 2);
        l.Spike(1134);
        l.Spike(1135);
        l.Pillar(1144, 2, 1);

        return l;
    }

    /// <summary>X (in world units) of the finish line.</summary>
    public double FinishX => (Width - 2) * GameWorld.Tile;
}
