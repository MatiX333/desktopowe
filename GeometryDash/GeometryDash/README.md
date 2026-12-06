# Geometry Dash Clone (WPF, .NET 10)

Open `GeometryDash/GeometryDash.csproj` in Visual Studio 2022/2026 (or run `dotnet run --project GeometryDash`).

Requires the .NET 10 SDK and Windows. For an older SDK, change `TargetFramework` in the .csproj
(e.g. `net9.0-windows` or `net8.0-windows`).

## Controls
- SPACE / UP / W / left mouse: jump (cube) - hold to keep jumping; hold to fly up (ship)
- R: restart, ESC: quit

## Game modes and portals
- **Ship portal** (pink): you turn into a ship. Hold = fly up, release = sink. Touching the top/bottom of a
  block only slides you along it; hitting a block from the side or a spike kills you.
- **Cube portal** (green): back to the cube.
- **Speed portals**: red = x1.4 (faster), blue = x1.0 (normal), yellow = slower (e.g. x0.8). The multiplier is
  shown above the portal and in the HUD.

## Level
The level lasts about 2 minutes (6 parts: cube warm-up, ship, cube, SPEED UP + fast cube, fast ship ->
SLOW DOWN -> ship, final cube). All of it is in `Level.cs` (`Level.Build()`):
`Pillar(x, width, height)`, `Hang(x, width, count)` (from the ceiling), `Spike(x, onTop)`, `SpikeDown(x, fromTop)`,
`ShipPortal(x, h)`, `CubePortal(x, h)`, `SpeedPortal(x, multiplier, h)`.
Physics constants (incl. ship) are at the top of `GameWorld.cs`.

## Assets
`ship.png` and `portal_*.png` were cut out of the reference screenshots (background removed; the portal was
recoloured for the cube / speed variants).
