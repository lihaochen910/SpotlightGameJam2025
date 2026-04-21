using System.Numerics;
using Foster.Framework;
using MoonTools.ECS;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.Relations;
using SpotlightGameJam2025.Utilities;
using BoxCollider = SpotlightGameJam2025.Components.BoxCollider;
using Transform = SpotlightGameJam2025.Components.Transform;


namespace SpotlightGameJam2025;

public sealed class Enemy03LogicStateSystem : MoonTools.ECS.System {

	private readonly Filter _enemyFilter;
	private readonly Filter _enemyStateTransitionPendingFilter;
	private readonly Filter _enemyWithoutStateFilter;
	private readonly Filter _enemyDamageTakenFilter;

	public Enemy03LogicStateSystem( World world ) : base( world ) {
		_enemyFilter = FilterBuilder
						.Include< Enemy03StateController >()
						.Exclude< EnemyStateTransitionPending >()
						.Build();

		_enemyStateTransitionPendingFilter = FilterBuilder
											  .Include< Enemy03StateController >()
											  .Include< EnemyStateTransitionPending >()
											  .Build();

		_enemyWithoutStateFilter = FilterBuilder
									.Include< Enemy03StateController >()
									.Exclude< EnemyState >()
									.Build();
		
		_enemyDamageTakenFilter = FilterBuilder
								  .Include< Enemy03StateController >()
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
			Set( entity, new EnemyState( EEnemyState.Idle ) );
		}
	}

	private void ProcessStateEnterAndExit() {
		// State Enter/Exit
		foreach ( var entity in _enemyStateTransitionPendingFilter.Entities ) {
			
			ref var rigidbody = ref Get< ArcadeRigidbody >( entity );
			ref var movement = ref Get< ActorMovement >( entity );
			ref var damageReceiver = ref Get< DamageReceiver >( entity );
			
			Entity? enemySpriteEnt = FindEnemySpriteEntity( entity );
			Entity? enemyDamageEnt = FindEnemyDamageCasterEntity( entity );
			ref var enemyDamageCaster = ref Get< DamageCaster >( enemyDamageEnt.Value );
			var enemyDamageBoxCollider = RefValueStorage< Nez.Collider >.GetValue( Get< BoxCollider >( enemyDamageEnt.Value ).Id ) as Nez.BoxCollider;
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
				case EEnemyState.Attack_01:
					enemyDamageBoxCollider.IsEnabled = false;
					enemyDamageCaster.DisableAndClean( enemyDamageEnt.Value, World );
					break;
				case EEnemyState.Hurt_01:
					rigidbody.ShouldUseGravity = true;
					rigidbody.GravityScale = 1f;
					break;
			}
			
			// Enter
			switch ( enemyStateTransition.To ) {
				case EEnemyState.Idle:
					spriteAnimationState.SetAnimation( "idle", true );
					break;
				case EEnemyState.Run:
					spriteAnimationState.SetAnimation( "run", true );
					break;
				case EEnemyState.Attack_01:
					
					spriteAnimationState.SetAnimation( "attack" );
					break;
				case EEnemyState.Hurt_01:
					spriteAnimationState.SetAnimation( Rng.Randomized().Choose( "hit01", "hit02", "hit03" ) );
					rigidbody.GravityScale = 0.5f;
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
			
			ref var enemyMovement = ref Get< ActorMovement >( entity );
			ref var enemyFaceDirection = ref Get< ActorFaceDirection >( entity );
			
			ref var enemyState = ref Get< EnemyState >( entity );
			Entity? enemySpriteEnt = FindEnemySpriteEntity( entity );
			Entity? enemyDamageEntity = FindEnemyDamageCasterEntity( entity );
			ref var enemySpriteTransform = ref Get< Transform >( enemySpriteEnt.Value );
			ref var enemySpriteAnimationState = ref Get< SpriteAnimationState >( enemySpriteEnt.Value );
			ref var enemyDamageCaster = ref Get< DamageCaster >( enemyDamageEntity.Value );
			var enemyDamageBoxCollider = RefValueStorage< Nez.Collider >.GetValue( Get< BoxCollider >( enemyDamageEntity.Value ).Id ) as Nez.BoxCollider;
			
			var moveAxisInput = Vector2.Zero;
			if ( Has< InputMoveAxis >( entity ) ) {
				moveAxisInput = Get< InputMoveAxis >( entity ).Value;
			}

			// Update
			switch ( enemyState.Value ) {
				case EEnemyState.Idle:
					if ( Has< InputMoveAxis >( entity ) ) {
						PushStateTransition( entity, EEnemyState.Run );
					}
					if ( Has< InputAttackHit >( entity ) ) {
						PushStateTransition( entity, EEnemyState.Attack_01 );
					}
					break;
				case EEnemyState.Run:
					// Log.Info($"[{Time.FrameCount}] run {moveAxisInput}");
					if ( moveAxisInput.IsZero() ) {
						PushStateTransition( entity, EEnemyState.Idle );
					}
					else {
						enemyMovement.Input = moveAxisInput;

						var sign = MathF.Sign( moveAxisInput.X );
						SyncSpriteFace( sign, ref enemySpriteTransform );
						enemyFaceDirection.Value = sign > 0 ? EActorFaceDirection.E : EActorFaceDirection.W;
					}
					if ( Has< InputAttackHit >( entity ) ) {
						PushStateTransition( entity, EEnemyState.Attack_01 );
					}
					break;
				case EEnemyState.Attack_01:
					if ( enemySpriteAnimationState.Time > 1f ) {
						PushStateTransition( entity, EEnemyState.Idle );
					}
					
					enemyDamageBoxCollider.IsEnabled = false;
					enemyDamageCaster.Disable();
					
					if ( enemySpriteAnimationState.FrameIndex is 4 or 5 ) {
						var boxCollider = RefValueStorage< Nez.Collider >.GetValue( Get< BoxCollider >( enemyDamageEntity.Value ).Id ) as Nez.BoxCollider;
						var pushForce = Vector2.Zero;
						if ( Has< ActorDamagePushForce >( entity ) ) {
							ref var actorDamageForce = ref Get< ActorDamagePushForce >( entity );
							pushForce = actorDamageForce.Value;
						}
						
						enemyDamageBoxCollider.IsEnabled = true;
						enemyDamageCaster.ActiveWithDamageInfo(
							new DamageInfo( damage: 10f,
								damageForce: new Vector2( enemyFaceDirection.Value == EActorFaceDirection.E ? pushForce.X : -pushForce.X, pushForce.Y ) ),
							hitMode: EDamageCasterHitMode.OncePerActivation ); // Single hit per target
						boxCollider.SetSize( 20.9f, 17.5f );
						boxCollider.LocalOffset = enemyFaceDirection.Value == EActorFaceDirection.E
							? new Vector2( 13.4f, -13.6f )
							: new Vector2( -3.2f, -13.6f );
					}
					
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
	
	private void SyncSpriteFace( int sign, ref Transform transform ) {
		transform.Position = sign > 0 ? new Vector2( 5.3f, -3.7f ) : new Vector2( 4.2f, -3.7f );
		transform.Scale = new Vector2( sign, transform.Scale.Y );
	}
	
}
