using System.Numerics;
using Nez.UI;


namespace SpotlightGameJam2025.Components;

public readonly record struct Player;
public readonly record struct PlayerInput;


public record struct PlayerExpWidget {
	
	[RefValue( typeof( Element ) )]
	public int WidgetId { get; set; }
	
	public PlayerExpWidget( int widgetId ) {
		WidgetId = widgetId;
	}
		
}


public record struct PlayerHealthWidget {
	
	[RefValue( typeof( Element ) )]
	public int Id { get; set; }
	
	public PlayerHealthWidget( int id ) {
		Id = id;
	}
}


public readonly record struct InputMoveAxis( Vector2 Value );
public readonly record struct InputJumpHit;
public readonly record struct InputAttackHit;


public enum EPlayerState {
	Idle,
	Walk,
	Run,
	Hurt,
	Dying,
	Dead,
	
	JumpStart,
	JumpRaise,
	JumpTop,
	JumpDecline,
	JumpEnd,
	
	Attack_0,
	
	AirAttack_0, // 类马里奥
	AirAttack_1, // 类铲子骑士
	
}


public readonly record struct PlayerStateController;
public record struct PlayerState( EPlayerState Value ) {

	public static implicit operator EPlayerState( PlayerState playerState ) => playerState.Value;

}


public readonly record struct PlayerStateTransitionPending( EPlayerState To, bool Force = false );


public readonly struct PlayerStateIdle;
public readonly struct PlayerStateRun;
public readonly struct PlayerStateJump;
