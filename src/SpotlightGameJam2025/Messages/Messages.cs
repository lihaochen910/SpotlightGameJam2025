using MoonTools.ECS;


namespace SpotlightGameJam2025.Messages;

public enum EGameOverReason {
	PlayerDead
}

// public readonly record struct OnTriggerEnterMessage( int ColliderId, );
public readonly record struct GameOver( EGameOverReason Reason );

public readonly record struct PlayerDead( Entity Player );
