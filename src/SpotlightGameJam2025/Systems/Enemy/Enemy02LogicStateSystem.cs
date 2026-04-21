using System.Numerics;
using MoonTools.ECS;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.Relations;
using SpotlightGameJam2025.Utilities;
using BoxCollider = SpotlightGameJam2025.Components.BoxCollider;
using Transform = SpotlightGameJam2025.Components.Transform;


namespace SpotlightGameJam2025;

public sealed class Enemy02LogicStateSystem : MoonTools.ECS.System {

	private readonly Filter _enemyFilter;
	private readonly Filter _enemyStateTransitionPendingFilter;
	private readonly Filter _enemyWithoutStateFilter;
	private readonly Filter _enemyDamageTakenFilter;

	public Enemy02LogicStateSystem( World world ) : base( world ) {
		_enemyFilter = FilterBuilder
						.Include< Enemy02StateController >()
						.Exclude< EnemyStateTransitionPending >()
						.Build();

		_enemyStateTransitionPendingFilter = FilterBuilder
											  .Include< Enemy02StateController >()
											  .Include< EnemyStateTransitionPending >()
											  .Build();

		_enemyWithoutStateFilter = FilterBuilder
									.Include< Enemy02StateController >()
									.Exclude< EnemyState >()
									.Build();
		
		_enemyDamageTakenFilter = FilterBuilder
								  .Include< Enemy02StateController >()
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
				case EEnemyState.Hurt_02:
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
				case EEnemyState.AttackStart_01:
					spriteAnimationState.SetAnimation( "attack_start" );
					break;
				case EEnemyState.Attack_01:
					enemyDamageBoxCollider.IsEnabled = true;
					spriteAnimationState.SetAnimation( "attack_loop", loop: true );
					break;
				case EEnemyState.Hurt_01:
					spriteAnimationState.SetAnimation( "hit01" );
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
						PushStateTransition( entity, EEnemyState.AttackStart_01 );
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
						PushStateTransition( entity, EEnemyState.AttackStart_01 );
					}
					break;
				case EEnemyState.AttackStart_01:
					if ( enemySpriteAnimationState.NormalizedTime >= 1f ) {
						PushStateTransition( entity, EEnemyState.Attack_01 );
					}
					break;
				case EEnemyState.Attack_01:
					if ( enemySpriteAnimationState.Time > 1f ) {
						PushStateTransition( entity, EEnemyState.Idle );
					}

					var boxCollider = RefValueStorage< Nez.Collider >.GetValue( Get< BoxCollider >( enemyDamageEntity.Value ).Id ) as Nez.BoxCollider;
					var pushForce = Vector2.Zero;
					if ( Has< ActorDamagePushForce >( entity ) ) {
						ref var actorDamageForce = ref Get< ActorDamagePushForce >( entity );
						pushForce = actorDamageForce.Value;
					}
						
					enemyDamageCaster.ActiveWithDamageInfo(
						new DamageInfo( damage: 10f,
							damageForce: new Vector2( enemyFaceDirection.Value == EActorFaceDirection.E ? pushForce.X : -pushForce.X, pushForce.Y ) ),
						hitMode: EDamageCasterHitMode.OncePerActivation ); // Single hit per target
					boxCollider.SetSize( 28.5f, 21.1f );
					boxCollider.LocalOffset = enemyFaceDirection.Value == EActorFaceDirection.E
						? new Vector2( 5.6f, -11.9f )
						: new Vector2( 4.2f, -11.9f );
					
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
		transform.Position = sign > 0 ? new Vector2( 5.3f, 0.8f ) : new Vector2( 4.2f, 0.8f );
		transform.Scale = new Vector2( sign, transform.Scale.Y );
	}
	
}
