using System.Numerics;
using Nez.UI;


namespace SpotlightGameJam2025 {

	public enum EActorTeam {
		Player,
		Enemy,
		Neutral,
		// Environment
	}


	public enum EActorFaceDirection {
		W,
		E,
		Unknown
	}
	
}


namespace SpotlightGameJam2025.Components {

	public record struct ActorTeam( EActorTeam Value );
	public record struct ActorHealth( float Value, float MaxValue );
	public record struct ActorLevel( int Value );
	public record struct ActorExperience( int Value, int Required );
	public record struct ActorLevelUpPending( int Add );

	
	public record struct ActorHealthWidget {
	
		[RefValue( typeof( Element ) )]
		public int WidgetId { get; set; }

		public Vector2 Pivot { get; set; }

		public ActorHealthWidget( int widgetId, Vector2 pivot = default ) {
			WidgetId = widgetId;
			Pivot = pivot;
		}
		
	}
	
	public record struct ActorMovement(
		float Speed,
		float SpeedMultiplier = 1f,
		bool InstantAcceleration = false,
		float SpeedAccelerationOnGround = 20f,
		float SpeedAccelerationInAir = 20f,
		Vector2 Input = default );


	public record struct ActorMovementState(
		float HorizontalMovementForce = 0f,
		float NormalizedHorizontalSpeed = 0f
	);

	
	public record struct ActorFaceDirection( EActorFaceDirection Value );


	public record struct ActorDamagePower( float Value );
	public record struct ActorDamagePushForce( Vector2 Value );
	
	
	public record struct DropExperienceCollector;
	public record struct DropExperienceWhenDestroy( int Value );
	public record struct DroppedExperience( int Value );
	
}

