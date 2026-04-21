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

public sealed class Enemy01LogicStateSystem : MoonTools.ECS.System {

	private readonly Filter _enemyFilter;
	private readonly Filter _enemyStateTransitionPendingFilter;
	private readonly Filter _enemyWithoutStateFilter;
	private readonly Filter _enemyDamageTakenFilter;

	public Enemy01LogicStateSystem( World world ) : base( world ) {
		_enemyFilter = FilterBuilder
						.Include< Enemy01StateController >()
						.Exclude< EnemyStateTransitionPending >()
						.Build();

		_enemyStateTransitionPendingFilter = FilterBuilder
											  .Include< Enemy01StateController >()
											  .Include< EnemyStateTransitionPending >()
											  .Build();

		_enemyWithoutStateFilter = FilterBuilder
									.Include< Enemy01StateController >()
									.Exclude< EnemyState >()
									.Build();
		
		_enemyDamageTakenFilter = FilterBuilder
								  .Include< Enemy01StateController >()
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
				case EEnemyState.Attack_01:
					enemyDamageBoxCollider.IsEnabled = true;
					spriteAnimationState.SetAnimation( "attack" );
					break;
				case EEnemyState.Hurt_01:
					spriteAnimationState.SetAnimation( "hit01" );
					rigidbody.GravityScale = 0.5f;
					break;
				case EEnemyState.Hurt_02:
					spriteAnimationState.SetAnimation( "hit02" );
					rigidbody.GravityScale = 0.5f;
					break;
				case EEnemyState.Dying:
					rigidbody.Velocity = Vector2.Zero;
					rigidbody.ShouldUseGravity = false;
					damageReceiver.Enabled = false;
					spriteAnimationState.SetAnimation( "die" );

					if ( !Has< TPoseGlitch >( entity ) ) {
						Remove< Mass >( entity );
					}

					if ( Has< DamageTakenDeadZone >( entity ) ) {
						Remove< Mass >( entity );
					}
					
					break;
				case EEnemyState.TPose:
					Remove<UtilityAIController>( entity );
					rigidbody.ShouldUseGravity = true;
 					damageReceiver.Enabled = true;
					spriteAnimationState.SetAnimation( "Tpos", loop: true );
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
					if ( enemySpriteAnimationState.NormalizedTime >= 1f ) {
						PushStateTransition( entity, EEnemyState.Idle );
					}

					if ( enemySpriteAnimationState.FrameIndex > 4 ) {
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
						boxCollider.SetSize( 11.2f, 7.4f );
						boxCollider.LocalOffset = enemyFaceDirection.Value == EActorFaceDirection.E
							? new Vector2( 20.4f, -10.1f )
							: new Vector2( -11.2f, -10.1f );
					}
					else {
						enemyDamageCaster.Disable();
					}
					
					break;
				case EEnemyState.Hurt_01:
				case EEnemyState.Hurt_02:
					if ( Has< DamageTaken >( entity ) ) {
						enemySpriteAnimationState.AnimationTime = 0f;
					}
					
					if ( enemySpriteAnimationState.NormalizedTime > 3f ) {
						Set( entity, new EnemyStateTransitionPending( EEnemyState.Idle ) );
					}
					break;
				case EEnemyState.Dying:
					if ( enemySpriteAnimationState.NormalizedTime > 1f ) {
						if ( Has< TPoseGlitch >( entity ) ) {
							if ( !Has< DamageTakenDeadZone >( entity ) ) {
								Set( entity, new EnemyStateTransitionPending( EEnemyState.TPose ) );
							}
							else {
								Set( entity, new EnemyStateTransitionPending( EEnemyState.Dead ) );
							}
						}
						else {
							Set( entity, new EnemyStateTransitionPending( EEnemyState.Dead ) );
						}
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
					Set( entity, new EnemyStateTransitionPending( Mathf.RandomBool() ? EEnemyState.Hurt_01 : EEnemyState.Hurt_02 ) );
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
