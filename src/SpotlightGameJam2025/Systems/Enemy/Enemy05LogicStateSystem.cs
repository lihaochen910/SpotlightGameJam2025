using System.Numerics;
using Foster.Framework;
using MoonTools.ECS;
using Nez;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.Relations;
using SpotlightGameJam2025.Utilities;
using BoxCollider = SpotlightGameJam2025.Components.BoxCollider;
using Transform = SpotlightGameJam2025.Components.Transform;


namespace SpotlightGameJam2025;

public sealed class Enemy05LogicStateSystem : MoonTools.ECS.System {

	private readonly Filter _enemyFilter;
	private readonly Filter _enemyStateTransitionPendingFilter;
	private readonly Filter _enemyWithoutStateFilter;
	private readonly Filter _enemyDamageTakenFilter;

	public Enemy05LogicStateSystem( World world ) : base( world ) {
		_enemyFilter = FilterBuilder
						.Include< ArcadeRigidbodyState >()
						.Include< Enemy05StateController >()
						.Exclude< EnemyStateTransitionPending >()
						.Build();

		_enemyStateTransitionPendingFilter = FilterBuilder
											  .Include< Enemy05StateController >()
											  .Include< EnemyStateTransitionPending >()
											  .Build();

		_enemyWithoutStateFilter = FilterBuilder
									.Include< Enemy05StateController >()
									.Exclude< EnemyState >()
									.Build();
		
		_enemyDamageTakenFilter = FilterBuilder
								  .Include< Enemy05StateController >()
								  .Include< EnemyState >()
								  .Include< DamageTaken >()
								  .Build();
	}
	
	private Entity? FindEnemySpriteEntity( Entity enemy ) {
		var relations = World.OutRelations< TransformParentChildRelation >( enemy );
		foreach ( var relation in relations ) {
			if ( Has< Components.Sprite >( relation ) ) {
				return relation;
			}
		}

		return null;
	}
	
	private Entity? FindEnemyDamageCasterEntity( Entity enemy ) {
		var relations = World.OutRelations< TransformParentChildRelation >( enemy );
		foreach ( var relation in relations ) {
			if ( Has< DamageCaster >( relation ) ) {
				return relation;
			}
		}

		return null;
	}

	public override void Update( TimeSpan delta ) {
		ProcessStateInitialize();
		ProcessStateEnterAndExit();
		ProcessStateUpdate();
		ProcessDamage();
	}

	private void ProcessStateInitialize() {
		foreach ( var entity in _enemyWithoutStateFilter.Entities ) {
			Set( entity, new EnemyState( EEnemyState.Drop ) );
		}
	}

	private void ProcessStateEnterAndExit() {
		// State Enter/Exit
		foreach ( var entity in _enemyStateTransitionPendingFilter.Entities ) {
			
			ref var rigidbody = ref Get< ArcadeRigidbody >( entity );
			ref var movement = ref Get< ActorMovement >( entity );
			ref var damageReceiver = ref Get< DamageReceiver >( entity );
			
			Entity? enemySpriteEnt = FindEnemySpriteEntity( entity );
			ref var enemyStateCurrent = ref Get< EnemyState >( entity );
			ref var enemyStateTransition = ref Get< EnemyStateTransitionPending >( entity );
			if ( enemyStateCurrent.Value == enemyStateTransition.To &&
				 !enemyStateTransition.Force ) {
				Remove< EnemyStateTransitionPending >( entity );
				continue;
			}
			
			ref var spriteAnimationState = ref Get< SpriteAnimationState >( enemySpriteEnt.Value );

			// Exit
			switch ( enemyStateCurrent.Value ) {
				case EEnemyState.Idle:
					break;
				case EEnemyState.Run:
					movement.Input = Vector2.Zero;
					break;
				case EEnemyState.Hurt_01:
					rigidbody.ShouldUseGravity = true;
					rigidbody.GravityScale = 1f;
					break;
			}
			
			// Enter
			switch ( enemyStateTransition.To ) {
				case EEnemyState.Drop:
					spriteAnimationState.SetAnimation( "down", true );
					break;
				case EEnemyState.DropEnd:
					spriteAnimationState.SetAnimation( "landing" );
					break;
				case EEnemyState.Idle:
					spriteAnimationState.SetAnimation( "down", true );
					break;
				case EEnemyState.Run:
					spriteAnimationState.SetAnimation( "run", true );
					break;
				case EEnemyState.Attack_01:
					
					spriteAnimationState.SetAnimation( "attack" );
					break;
				case EEnemyState.Hurt_01:
					spriteAnimationState.SetAnimation( Mathf.RandomBool() ? "hit01" : "hit02" );
					break;
				case EEnemyState.Dying:
					rigidbody.Velocity = Vector2.Zero;
					rigidbody.ShouldUseGravity = false;
					damageReceiver.Enabled = false;
					spriteAnimationState.SetAnimation( "die" );
					Remove<Mass>( entity );
					break;
				case EEnemyState.Dead:
					World.PendingDestroy( entity );
					break;
			}
			
			enemyStateCurrent.Value = enemyStateTransition.To;
			
			Remove< EnemyStateTransitionPending >( entity );
		}
	}

	private void ProcessStateUpdate() {
		foreach ( var entity in _enemyFilter.Entities ) {
			if ( !Has< EnemyState >( entity ) ) {
				continue;
			}
			
			ref var arcadeRigidbodyState = ref Get< ArcadeRigidbodyState >( entity );
			ref var enemyMovement = ref Get< ActorMovement >( entity );
			
			ref var enemyState = ref Get< EnemyState >( entity );
			Entity? enemySpriteEnt = FindEnemySpriteEntity( entity );
			ref var enemySpriteTransform = ref Get< Transform >( enemySpriteEnt.Value );
			ref var enemySpriteAnimationState = ref Get< SpriteAnimationState >( enemySpriteEnt.Value );
			var moveAxisInput = Vector2.Zero;
			if ( Has< InputMoveAxis >( entity ) ) {
				moveAxisInput = Get< InputMoveAxis >( entity ).Value;
			}

			// Update
			switch ( enemyState.Value ) {
				case EEnemyState.Drop:
					if ( arcadeRigidbodyState.IsCollidingBelow ) {
						PushStateTransition( entity, EEnemyState.DropEnd );
					}
					break;
				case EEnemyState.DropEnd:
					if ( enemySpriteAnimationState.Time >= 1f ) {
						PushStateTransition( entity, EEnemyState.Idle );
					}
					break;
				case EEnemyState.Idle:
					if ( Has< InputAttackHit >( entity ) ) {
						PushStateTransition( entity, EEnemyState.Attack_01 );
					}
					break;
				case EEnemyState.Attack_01:
					// if ( enemySpriteAnimationState.Time > 1f ) {
					// 	PushStateTransition( entity, EEnemyState.Idle );
					// }
					break;
				case EEnemyState.Hurt_01:
					if ( Has< DamageTaken >( entity ) ) {
						enemySpriteAnimationState.AnimationTime = 0f;
					}
					
					if ( enemySpriteAnimationState.NormalizedTime > 3f ) {
						Set( entity, new EnemyStateTransitionPending( EEnemyState.Idle ) );
					}
					break;
				case EEnemyState.Dying:
					if ( enemySpriteAnimationState.NormalizedTime > 1f ) {
						Set( entity, new EnemyStateTransitionPending( EEnemyState.Dead ) );
					}
					break;
			}
		}
	}

	private void ProcessDamage() {
		// Damage Handle
		foreach ( var entity in _enemyDamageTakenFilter.Entities ) {
			ref var enemyState = ref Get< EnemyState >( entity );
			ref var enemyHealth = ref Get< ActorHealth >( entity );

			if ( Has< TPoseGlitch >( entity ) && enemyState.Value is EEnemyState.TPose ) {
				if ( Has< DamageTakenDeadZone >( entity ) ) {
					Set( entity, new EnemyStateTransitionPending( EEnemyState.Dying ) );
				}
				else {
					Remove< DamageTaken >( entity );
				}
				continue;
			}

			if ( enemyState.Value != EEnemyState.Dying &&
				 enemyState.Value != EEnemyState.Dead ) {
				if ( enemyHealth.Value > 0f ||
					 ( Has< HealthGlitch >( entity ) && !Has< DamageTakenDeadZone >( entity ) ) ) {
					Set( entity, new EnemyStateTransitionPending( EEnemyState.Hurt_01 ) );
				}
				else {
					Set( entity, new EnemyStateTransitionPending( EEnemyState.Dying ) );
				}
			}
			
			Remove< DamageTaken >( entity );
		}
	}
	
	private void PushStateTransition( Entity enemy, EEnemyState nextState ) {
		Set( enemy, new EnemyStateTransitionPending( nextState ) );
	}
	
}
