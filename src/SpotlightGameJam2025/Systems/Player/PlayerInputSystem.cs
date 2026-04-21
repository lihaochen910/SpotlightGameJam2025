using Foster.Framework;
using MoonTools.ECS;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.Utilities;


namespace SpotlightGameJam2025;

public class PlayerInputSystem : MoonTools.ECS.System {

	private readonly Filter _playerInputFilter;
	private Game _game;
	private Controls _controls;

	public PlayerInputSystem( World world, IServiceRegistry registry ) : base( world ) {
		_playerInputFilter = FilterBuilder.Include< PlayerInput >().Build();
		_game = registry.GetService< Game >();
		_controls = _game.Controls;
	}

	public override void Update( TimeSpan delta ) {
		foreach ( var entity in _playerInputFilter.Entities ) {
			if ( !_controls.Move.Value.IsZero() ) {
				Set( entity, new InputMoveAxis( _controls.Move.Value ) );
			}
			else {
				Remove< InputMoveAxis >( entity );
			}

			if ( _controls.Jump.Pressed ) {
				Set( entity, new InputJumpHit() );
			}
			else {
				Remove< InputJumpHit >( entity );
			}
			
			if ( _controls.Attack.Pressed ) {
				Set( entity, new InputAttackHit() );
			}
			else {
				Remove< InputAttackHit >( entity );
			}
		}
	}
	
}
