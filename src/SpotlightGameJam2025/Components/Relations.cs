using MoonTools.ECS;


namespace SpotlightGameJam2025.Relations;

public readonly record struct TransformParentChildRelation;


public readonly record struct TriggerWith( int ColliderId, Entity Entity );
public readonly record struct TriggerStayWith( int ColliderId, Entity Entity );
public readonly record struct TriggerExitWith( int ColliderId, Entity Entity );
public readonly record struct CollisionWith( int ColliderId, Entity Entity );
public readonly record struct CollisionStayWith( int ColliderId, Entity Entity );
public readonly record struct CollisionExitWith( int ColliderId, Entity Entity );
