using System.Numerics;


namespace SpotlightGameJam2025.Components;

public record struct Background( Vector2 Size, Vector2 ScrollOffset = default, Vector2 SideWallLOffset = default, Vector2 SideWallROffset = default );
