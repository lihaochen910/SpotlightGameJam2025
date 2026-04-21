using MoonTools.ECS;
using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025;

public class EnemyInputPostFrameSystem : MoonTools.ECS.System {

	private readonly Filter _enemyInputFilter;

	public EnemyInputPostFrameSystem( World world ) : base( world ) {
		_enemyInputFilter = FilterBuilder.Include< EnemyInput >().Build();
	}

	public override void Update( TimeSpan delta ) {
		foreach ( var entity in _enemyInputFilter.Entities ) {
			// Remove< InputMoveAxis >( entity );
			Remove< InputAttackHit >( entity );
			Remove< InputJumpHit >( entity );
		}
	}

}
