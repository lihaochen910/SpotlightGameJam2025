using System.Collections.Immutable;
using MoonTools.ECS;


namespace SpotlightGameJam2025.Components;

public record struct BoxCollider( int Id );
public record struct CircleCollider( int Id );

public record struct ColliderTriggerHelperHandle( int Id );

public record struct TriggerStay( Entity[] Entities );
